using Godot;
using NightHongKong.Core.Content;
using NightHongKong.Core.Events;
using NightHongKong.Core.Identifiers;
using NightHongKong.Core.Randomness;
using NightHongKong.Core.Settings;
using NightHongKong.Core.Time;
using NightHongKong.DaiPaiDong.Content;

namespace NightHongKong.DaiPaiDong.App;

public partial class AppServices : Node
{
    private EventStream? _eventStream;
    private GameClock? _gameClock;
    private IRandomSource? _random;
    private IStableIdGenerator? _stableIds;
    private SettingsService? _settingsService;
    private ContentCatalog? _content;
    private IReadOnlyList<ContentIssue> _contentIssues = [];
    private IDisposable? _speedLogSubscription;
    private IDisposable? _minuteLogSubscription;

    public IEventStream Events =>
        _eventStream ?? throw new InvalidOperationException("App services are not ready.");

    public IGameClock Clock =>
        _gameClock ?? throw new InvalidOperationException("App services are not ready.");

    public IRandomSource Random =>
        _random ?? throw new InvalidOperationException("App services are not ready.");

    public IStableIdGenerator StableIds =>
        _stableIds ?? throw new InvalidOperationException("App services are not ready.");

    public AppSettings CurrentSettings { get; private set; } = AppSettings.Default;

    public bool SettingsUsingDefaults { get; private set; } = true;

    public ContentCatalog Content =>
        _content ?? throw new InvalidOperationException("App services are not ready.");

    public IReadOnlyList<ContentIssue> ContentIssues => _contentIssues;

    public override void _Ready()
    {
        var seed = System.Random.Shared.NextInt64();
        _eventStream = new EventStream();
        _gameClock = new GameClock(_eventStream);
        _random = new SeededRandomSource(seed);
        _stableIds = new GuidStableIdGenerator();

        _settingsService = new SettingsService(ProjectSettings.GlobalizePath("user://settings.json"));
        var settingsResult = _settingsService.Load();
        CurrentSettings = settingsResult.Settings;
        SettingsUsingDefaults = settingsResult.UsedDefaults;
        AppLogger.Configure(CurrentSettings.MinimumLogLevel);
        ApplyPlatformSettings(CurrentSettings);

        var contentLoad = new ContentCatalogLoader().LoadDirectory("res://data");
        _content = contentLoad.Catalog;
        _contentIssues = contentLoad.Issues.Concat(ContentValidator.Validate(_content)).ToArray();

        _speedLogSubscription = _eventStream.Subscribe<GameSpeedChanged>(OnGameSpeedChanged);
        _minuteLogSubscription = _eventStream.Subscribe<GameMinuteElapsed>(OnGameMinuteElapsed);
        ProcessMode = ProcessModeEnum.Always;

        if (settingsResult.Warning is not null)
        {
            AppLogger.Warning(nameof(AppServices), settingsResult.Warning);
        }

        foreach (var issue in _contentIssues)
        {
            if (issue.Severity == ContentIssueSeverity.Error)
            {
                AppLogger.Error(nameof(AppServices), $"Content {issue.Code} at {issue.Path}: {issue.Message}");
            }
            else
            {
                AppLogger.Warning(nameof(AppServices), $"Content {issue.Code} at {issue.Path}: {issue.Message}");
            }
        }

        AppLogger.Info(nameof(AppServices), $"Core services ready; random_seed={seed}");
        AppLogger.Info(nameof(AppServices), $"Content entries={Content.Entries.Count}; issues={ContentIssues.Count}");
    }

    public void UpdateSettings(AppSettings settings, CancellationToken cancellationToken = default)
    {
        var service = _settingsService ?? throw new InvalidOperationException("App services are not ready.");
        service.Save(settings, cancellationToken);

        var previous = CurrentSettings;
        CurrentSettings = settings;
        SettingsUsingDefaults = false;
        AppLogger.Configure(settings.MinimumLogLevel);
        ApplyPlatformSettings(settings);
        Events.Publish(new SettingsChanged(previous, settings));
    }

    public override void _Process(double delta)
    {
        if (_gameClock is null)
        {
            return;
        }

        try
        {
            _gameClock.Advance(TimeSpan.FromSeconds(delta));
        }
        catch (AggregateException exception)
        {
            AppLogger.Error(nameof(AppServices), $"Game clock subscriber failure: {exception.Flatten().Message}");
        }
    }

    public override void _ExitTree()
    {
        _minuteLogSubscription?.Dispose();
        _minuteLogSubscription = null;
        _speedLogSubscription?.Dispose();
        _speedLogSubscription = null;
    }

    private static void OnGameSpeedChanged(GameSpeedChanged message) =>
        AppLogger.Info(nameof(AppServices), $"Game speed: {message.Previous} -> {message.Current}");

    private static void OnGameMinuteElapsed(GameMinuteElapsed message) =>
        AppLogger.Info(nameof(AppServices), $"Game minute: {message.Minute}");

    private static void ApplyPlatformSettings(AppSettings settings)
    {
        var masterBus = AudioServer.GetBusIndex("Master");
        if (masterBus >= 0)
        {
            var decibels = settings.MasterVolume <= 0.0f ? -80.0f : Mathf.LinearToDb(settings.MasterVolume);
            AudioServer.SetBusVolumeDb(masterBus, decibels);
            AudioServer.SetBusMute(masterBus, settings.MasterVolume <= 0.0f);
        }

        if (!string.Equals(DisplayServer.GetName(), "headless", StringComparison.OrdinalIgnoreCase))
        {
            DisplayServer.WindowSetMode(
                settings.Fullscreen ? DisplayServer.WindowMode.Fullscreen : DisplayServer.WindowMode.Windowed);
        }
    }
}

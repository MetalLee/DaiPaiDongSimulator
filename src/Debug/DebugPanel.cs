using Godot;
using NightHongKong.Core.Settings;
using NightHongKong.DaiPaiDong.App;

namespace NightHongKong.DaiPaiDong.Debugging;

public partial class DebugPanel : CanvasLayer
{
    private Control? _panel;
    private Label? _sceneValue;
    private Label? _clockValue;
    private Label? _contentValue;
    private Label? _settingsValue;
    private AppServices? _services;
    private IDisposable? _settingsSubscription;
    private bool _sessionEnabled;
    private double _refreshRemaining;

    public bool IsPanelVisible => _panel?.Visible == true;

    public override void _Ready()
    {
        _panel = GetNode<Control>("%Panel");
        _sceneValue = GetNode<Label>("%SceneValue");
        _clockValue = GetNode<Label>("%ClockValue");
        _contentValue = GetNode<Label>("%ContentValue");
        _settingsValue = GetNode<Label>("%SettingsValue");
        _services = GetNode<AppServices>("/root/AppServices");
        _settingsSubscription = _services.Events.Subscribe<SettingsChanged>(OnSettingsChanged);
        _sessionEnabled = OS.IsDebugBuild() && _services.CurrentSettings.DebugPanelEnabled;
        _panel.Visible = false;
        ProcessMode = ProcessModeEnum.Always;
        RefreshSnapshot();

        if (OS.GetCmdlineUserArgs().Contains("--show-debug-panel", StringComparer.Ordinal))
        {
            ToggleVisibility();
        }
    }

    public override void _Input(InputEvent @event)
    {
        if (@event.IsActionPressed(InputActions.ToggleDebug))
        {
            ToggleVisibility();
            GetViewport().SetInputAsHandled();
            return;
        }

        if (IsPanelVisible && @event.IsActionPressed(InputActions.Cancel))
        {
            HidePanel();
            GetViewport().SetInputAsHandled();
        }
    }

    public override void _Process(double delta)
    {
        if (!IsPanelVisible)
        {
            return;
        }

        _refreshRemaining -= delta;
        if (_refreshRemaining <= 0.0)
        {
            RefreshSnapshot();
            _refreshRemaining = 0.25;
        }
    }

    public override void _ExitTree()
    {
        _settingsSubscription?.Dispose();
        _settingsSubscription = null;
    }

    public void SetEnabledForSession(bool enabled)
    {
        _sessionEnabled = OS.IsDebugBuild() && enabled;
        if (!_sessionEnabled)
        {
            HidePanel();
        }
    }

    public void ToggleVisibility()
    {
        if (!_sessionEnabled || _panel is null)
        {
            return;
        }

        _panel.Visible = !_panel.Visible;
        if (_panel.Visible)
        {
            RefreshSnapshot();
        }

        AppLogger.Debug(nameof(DebugPanel), $"Visible={_panel.Visible}");
    }

    private void HidePanel()
    {
        if (_panel is not null)
        {
            _panel.Visible = false;
        }
    }

    private void RefreshSnapshot()
    {
        if (_services is null || _sceneValue is null || _clockValue is null ||
            _contentValue is null || _settingsValue is null)
        {
            return;
        }

        _sceneValue.Text = GetTree().CurrentScene?.Name ?? "<none>";
        _clockValue.Text = $"{_services.Clock.Speed} · {_services.Clock.ElapsedWholeMinutes} min";
        _contentValue.Text = $"{_services.Content.Entries.Count} entries · {_services.ContentIssues.Count} issues";
        _settingsValue.Text = $"log={_services.CurrentSettings.MinimumLogLevel} · defaults={_services.SettingsUsingDefaults}";
    }

    private void OnSettingsChanged(SettingsChanged message)
    {
        _sessionEnabled = OS.IsDebugBuild() && message.Current.DebugPanelEnabled;
        if (!_sessionEnabled)
        {
            HidePanel();
        }

        RefreshSnapshot();
    }
}

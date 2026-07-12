using Godot;
using NightHongKong.Core.Time;
using NightHongKong.DaiPaiDong.App;

namespace NightHongKong.DaiPaiDong.UI;

public partial class MainMenu : Control
{
    private Button? _startButton;
    private Button? _quitButton;
    private IDisposable? _speedSubscription;

    public override void _Ready()
    {
        var services = GetNode<AppServices>("/root/AppServices");
        _speedSubscription = services.Events.Subscribe<GameSpeedChanged>(OnGameSpeedChanged);
        services.Clock.Pause();

        _startButton = GetNode<Button>("%StartButton");
        _quitButton = GetNode<Button>("%QuitButton");
        _startButton.Pressed += OnStartPressed;
        _quitButton.Pressed += OnQuitPressed;
        _startButton.GrabFocus();
        AppLogger.Info(nameof(MainMenu), "Main menu ready");
    }

    public override void _ExitTree()
    {
        _speedSubscription?.Dispose();
        _speedSubscription = null;

        if (_startButton is not null)
        {
            _startButton.Pressed -= OnStartPressed;
        }

        if (_quitButton is not null)
        {
            _quitButton.Pressed -= OnQuitPressed;
        }
    }

    private void OnStartPressed() =>
        SceneNavigator.ChangeTo(GetTree(), SceneNavigator.RestaurantPath);

    private void OnQuitPressed()
    {
        AppLogger.Info(nameof(MainMenu), "Quit requested");
        GetTree().Quit();
    }

    private static void OnGameSpeedChanged(GameSpeedChanged message) =>
        AppLogger.Info(nameof(MainMenu), $"Observed game speed {message.Current}");
}

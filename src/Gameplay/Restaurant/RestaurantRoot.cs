using Godot;
using NightHongKong.Core.Time;
using NightHongKong.DaiPaiDong.App;

namespace NightHongKong.DaiPaiDong.Gameplay.Restaurant;

public partial class RestaurantRoot : Control
{
    private Button? _returnButton;
    private IDisposable? _minuteSubscription;

    public override void _Ready()
    {
        var services = GetNode<AppServices>("/root/AppServices");
        _minuteSubscription = services.Events.Subscribe<GameMinuteElapsed>(OnGameMinuteElapsed);
        services.Clock.SetSpeed(GameSpeed.OneX);

        _returnButton = GetNode<Button>("%ReturnButton");
        _returnButton.Pressed += ReturnToMenu;
        _returnButton.GrabFocus();
        AppLogger.Info(nameof(RestaurantRoot), "Foundation restaurant loaded");
    }

    public override void _ExitTree()
    {
        _minuteSubscription?.Dispose();
        _minuteSubscription = null;

        if (_returnButton is not null)
        {
            _returnButton.Pressed -= ReturnToMenu;
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("ui_cancel"))
        {
            GetViewport().SetInputAsHandled();
            ReturnToMenu();
        }
    }

    private void ReturnToMenu() =>
        SceneNavigator.ChangeTo(GetTree(), SceneNavigator.MainMenuPath);

    private static void OnGameMinuteElapsed(GameMinuteElapsed message) =>
        AppLogger.Info(nameof(RestaurantRoot), $"Observed game minute {message.Minute}");
}

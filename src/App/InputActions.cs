namespace NightHongKong.DaiPaiDong.App;

public static class InputActions
{
    public const string MoveUp = "move_up";
    public const string MoveDown = "move_down";
    public const string MoveLeft = "move_left";
    public const string MoveRight = "move_right";
    public const string Interact = "interact";
    public const string PauseGame = "pause_game";
    public const string ToggleDebug = "toggle_debug";
    public const string Cancel = "ui_cancel";

    public static readonly string[] Required =
    [
        MoveUp,
        MoveDown,
        MoveLeft,
        MoveRight,
        Interact,
        PauseGame,
        ToggleDebug,
        Cancel
    ];
}

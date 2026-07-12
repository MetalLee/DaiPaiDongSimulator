using Godot;

namespace NightHongKong.DaiPaiDong.App;

public static class SceneNavigator
{
    public const string MainMenuPath = "res://scenes/app/main_menu.tscn";
    public const string RestaurantPath = "res://scenes/restaurant/restaurant.tscn";

    public static Error ChangeTo(SceneTree tree, string scenePath)
    {
        ArgumentNullException.ThrowIfNull(tree);
        ArgumentException.ThrowIfNullOrWhiteSpace(scenePath);

        AppLogger.Info(nameof(SceneNavigator), $"Changing scene to {scenePath}");
        var result = tree.ChangeSceneToFile(scenePath);
        if (result != Error.Ok)
        {
            AppLogger.Error(nameof(SceneNavigator), $"Scene change failed: {result}");
        }

        return result;
    }
}

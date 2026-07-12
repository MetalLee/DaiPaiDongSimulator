using Godot;

namespace NightHongKong.DaiPaiDong.Tests.Scenes;

public partial class SceneSmokeTests : Node
{
    private static readonly string[] ScenePaths =
    {
        "res://scenes/app/main_menu.tscn",
        "res://scenes/restaurant/restaurant.tscn"
    };

    public override void _Ready()
    {
        foreach (var path in ScenePaths)
        {
            var scene = ResourceLoader.Load<PackedScene>(path);
            if (scene is null)
            {
                GD.PushError($"[SCENE_SMOKE] Could not load {path}");
                GetTree().Quit(1);
                return;
            }

            var instance = scene.Instantiate();
            AddChild(instance);
            instance.Free();
            GD.Print($"[SCENE_SMOKE] Loaded {path}");
        }

        GD.Print("[SCENE_SMOKE] PASS");
        GetTree().Quit(0);
    }
}

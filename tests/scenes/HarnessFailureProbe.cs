using Godot;

namespace NightHongKong.DaiPaiDong.Tests.Scenes;

public partial class HarnessFailureProbe : Node
{
    public override void _Ready()
    {
        GD.Print("[HARNESS_FAILURE_PROBE] Intentional scene failure");
        GetTree().Quit(23);
    }
}

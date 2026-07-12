using Godot;

namespace NightHongKong.DaiPaiDong.Tests.Scenes;

public partial class HarnessHangProbe : Node
{
    public override void _Ready()
    {
        GD.Print("[HARNESS_HANG_PROBE] Intentional non-terminating scene");
    }
}

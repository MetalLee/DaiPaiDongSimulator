using Godot;
using NightHongKong.Core.Content;

namespace NightHongKong.DaiPaiDong.Content.Definitions;

[GlobalClass]
public partial class WorkerDefinition : ContentDefinition
{
    [Export]
    public WorkerRole Role { get; set; }

    [Export(PropertyHint.Range, "0,100000,1")]
    public int DailyWageCents { get; set; }

    [Export(PropertyHint.Range, "0.1,10,0.1")]
    public float MoveSpeed { get; set; } = 1.0f;
}

using Godot;

namespace NightHongKong.DaiPaiDong.Content.Definitions;

[GlobalClass]
public partial class DifficultyDefinition : ContentDefinition
{
    [Export(PropertyHint.Range, "0.1,5,0.05")]
    public float CustomerArrivalMultiplier { get; set; } = 1.0f;

    [Export(PropertyHint.Range, "0.1,5,0.05")]
    public float PatienceMultiplier { get; set; } = 1.0f;

    [Export(PropertyHint.Range, "0.1,5,0.05")]
    public float EconomyMultiplier { get; set; } = 1.0f;
}

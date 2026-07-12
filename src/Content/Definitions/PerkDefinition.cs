using Godot;

namespace NightHongKong.DaiPaiDong.Content.Definitions;

[GlobalClass]
public partial class PerkDefinition : ContentDefinition
{
    [Export]
    public string Description { get; set; } = string.Empty;

    [Export]
    public StatModifierDefinition[] Modifiers { get; set; } = [];
}

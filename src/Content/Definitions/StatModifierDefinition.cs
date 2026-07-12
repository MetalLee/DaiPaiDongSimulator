using Godot;
using NightHongKong.Core.Content;

namespace NightHongKong.DaiPaiDong.Content.Definitions;

[GlobalClass]
public partial class StatModifierDefinition : Resource
{
    [Export]
    public string StatKey { get; set; } = string.Empty;

    [Export]
    public StatModifierOperation Operation { get; set; }

    [Export]
    public float Value { get; set; }

    [Export]
    public int Priority { get; set; }
}

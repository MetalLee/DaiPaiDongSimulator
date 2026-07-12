using Godot;

namespace NightHongKong.DaiPaiDong.Content.Definitions;

[GlobalClass]
public partial class CustomerArchetypeDefinition : ContentDefinition
{
    [Export(PropertyHint.Range, "1,5,1")]
    public int MinimumPartySize { get; set; } = 1;

    [Export(PropertyHint.Range, "1,5,1")]
    public int MaximumPartySize { get; set; } = 1;

    [Export(PropertyHint.Range, "1,600,1")]
    public int BasePatienceMinutes { get; set; } = 60;
}

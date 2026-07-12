using Godot;

namespace NightHongKong.DaiPaiDong.Content.Definitions;

[GlobalClass]
public partial class DayDefinition : ContentDefinition
{
    [Export]
    public string DifficultyId { get; set; } = string.Empty;

    [Export(PropertyHint.Range, "0,1439,1")]
    public int PreparationStartMinute { get; set; } = 1020;

    [Export(PropertyHint.Range, "0,1439,1")]
    public int OpeningMinute { get; set; } = 1050;

    [Export(PropertyHint.Range, "0,1439,1")]
    public int StopNewCustomersMinute { get; set; } = 1320;

    [Export(PropertyHint.Range, "0,1439,1")]
    public int LastOrderMinute { get; set; } = 1350;
}

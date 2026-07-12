using Godot;

namespace NightHongKong.DaiPaiDong.Content.Definitions;

[GlobalClass]
public partial class IngredientDefinition : ContentDefinition
{
    [Export(PropertyHint.Range, "0,100000,1")]
    public int UnitCostCents { get; set; }

    [Export(PropertyHint.Range, "0,10000,1")]
    public int StartingQuantity { get; set; }
}

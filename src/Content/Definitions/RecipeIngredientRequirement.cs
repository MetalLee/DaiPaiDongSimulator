using Godot;

namespace NightHongKong.DaiPaiDong.Content.Definitions;

[GlobalClass]
public partial class RecipeIngredientRequirement : Resource
{
    [Export]
    public string IngredientId { get; set; } = string.Empty;

    [Export(PropertyHint.Range, "1,1000,1")]
    public int Amount { get; set; } = 1;
}

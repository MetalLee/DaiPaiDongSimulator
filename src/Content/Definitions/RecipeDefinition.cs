using Godot;

namespace NightHongKong.DaiPaiDong.Content.Definitions;

[GlobalClass]
public partial class RecipeDefinition : ContentDefinition
{
    [Export(PropertyHint.Range, "0,100000,1")]
    public int BasePriceCents { get; set; }

    [Export]
    public RecipeIngredientRequirement[] Ingredients { get; set; } = [];

    [Export]
    public RecipeStepDefinition[] Steps { get; set; } = [];
}

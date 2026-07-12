using Godot;
using NightHongKong.Core.Content;

namespace NightHongKong.DaiPaiDong.Content.Definitions;

[GlobalClass]
public partial class RecipeStepDefinition : Resource
{
    [Export]
    public string StepId { get; set; } = string.Empty;

    [Export]
    public RecipeStepType StepType { get; set; }

    [Export]
    public StationType Station { get; set; }

    [Export]
    public string[] PrerequisiteStepIds { get; set; } = [];

    [Export(PropertyHint.Range, "0.1,3600,0.1")]
    public float DurationSeconds { get; set; } = 1.0f;
}

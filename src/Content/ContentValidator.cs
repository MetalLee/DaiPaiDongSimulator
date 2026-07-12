using NightHongKong.Core.Content;
using NightHongKong.DaiPaiDong.Content.Definitions;

namespace NightHongKong.DaiPaiDong.Content;

public static class ContentValidator
{
    public static IReadOnlyList<ContentIssue> Validate(ContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        var adapterIssues = new List<ContentIssue>();
        var entries = catalog.Entries.Select(loaded => ToEntry(loaded, adapterIssues)).ToArray();
        adapterIssues.AddRange(ContentModelValidator.Validate(entries));
        return adapterIssues;
    }

    private static ContentEntry ToEntry(LoadedContentDefinition loaded, ICollection<ContentIssue> issues)
    {
        var definition = loaded.Definition;
        return definition switch
        {
            IngredientDefinition ingredient => Entry(ingredient, ContentKind.Ingredient, loaded.SourcePath),
            RecipeDefinition recipe => RecipeEntry(recipe, loaded.SourcePath, issues),
            CustomerArchetypeDefinition customer => Entry(customer, ContentKind.CustomerArchetype, loaded.SourcePath),
            WorkerDefinition worker => Entry(worker, ContentKind.Worker, loaded.SourcePath),
            PerkDefinition perk => Entry(perk, ContentKind.Perk, loaded.SourcePath),
            DayDefinition day => Entry(
                day,
                ContentKind.Day,
                loaded.SourcePath,
                [new ContentReference(day.DifficultyId ?? string.Empty, ContentKind.Difficulty, nameof(day.DifficultyId))]),
            DifficultyDefinition difficulty => Entry(difficulty, ContentKind.Difficulty, loaded.SourcePath),
            _ => throw new InvalidOperationException($"Unsupported definition type {definition.GetType().Name}.")
        };
    }

    private static ContentEntry Entry(
        ContentDefinition definition,
        ContentKind kind,
        string sourcePath,
        IReadOnlyList<ContentReference>? references = null) =>
        new(definition.Id ?? string.Empty, kind, sourcePath, references ?? []);

    private static ContentEntry RecipeEntry(
        RecipeDefinition recipe,
        string sourcePath,
        ICollection<ContentIssue> issues)
    {
        var references = new List<ContentReference>();
        var requirements = recipe.Ingredients ?? [];
        for (var index = 0; index < requirements.Length; index++)
        {
            var requirement = requirements[index];
            if (requirement is null)
            {
                issues.Add(new ContentIssue(
                    ContentIssueCodes.InvalidNestedResource,
                    sourcePath,
                    $"{nameof(recipe.Ingredients)}[{index}] is null."));
                continue;
            }

            references.Add(new ContentReference(
                requirement.IngredientId ?? string.Empty,
                ContentKind.Ingredient,
                $"{nameof(recipe.Ingredients)}[{index}].{nameof(requirement.IngredientId)}"));
        }

        var steps = new List<RecipeStepEntry>();
        var stepDefinitions = recipe.Steps ?? [];
        for (var index = 0; index < stepDefinitions.Length; index++)
        {
            var step = stepDefinitions[index];
            if (step is null)
            {
                issues.Add(new ContentIssue(
                    ContentIssueCodes.InvalidNestedResource,
                    sourcePath,
                    $"{nameof(recipe.Steps)}[{index}] is null."));
                continue;
            }

            steps.Add(new RecipeStepEntry(
                step.StepId ?? string.Empty,
                step.StepType,
                step.Station,
                step.PrerequisiteStepIds ?? []));
        }

        return new ContentEntry(
            recipe.Id ?? string.Empty,
            ContentKind.Recipe,
            sourcePath,
            references,
            new RecipeGraphEntry(steps));
    }
}

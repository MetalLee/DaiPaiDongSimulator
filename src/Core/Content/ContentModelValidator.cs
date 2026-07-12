namespace NightHongKong.Core.Content;

public static class ContentModelValidator
{
    public static IReadOnlyList<ContentIssue> Validate(IEnumerable<ContentEntry> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);

        var materialized = entries.ToArray();
        var issues = new List<ContentIssue>();
        var registry = new Dictionary<string, ContentEntry>(StringComparer.Ordinal);

        foreach (var entry in materialized)
        {
            if (!IsValidId(entry.Id))
            {
                issues.Add(new ContentIssue(
                    ContentIssueCodes.InvalidId,
                    entry.SourcePath,
                    $"Content ID '{entry.Id}' must use lower_snake_case."));
                continue;
            }

            if (!registry.TryAdd(entry.Id, entry))
            {
                issues.Add(new ContentIssue(
                    ContentIssueCodes.DuplicateId,
                    entry.SourcePath,
                    $"Content ID '{entry.Id}' is already defined at '{registry[entry.Id].SourcePath}'."));
            }
        }

        foreach (var entry in materialized)
        {
            ValidateReferences(entry, registry, issues);
            if (entry.Kind == ContentKind.Recipe)
            {
                ValidateRecipe(entry, issues);
            }
        }

        return issues;
    }

    private static void ValidateReferences(
        ContentEntry entry,
        IReadOnlyDictionary<string, ContentEntry> registry,
        ICollection<ContentIssue> issues)
    {
        foreach (var reference in entry.References)
        {
            if (!registry.TryGetValue(reference.TargetId, out var target) || target.Kind != reference.TargetKind)
            {
                issues.Add(new ContentIssue(
                    ContentIssueCodes.MissingReference,
                    entry.SourcePath,
                    $"Field '{reference.Field}' references missing {reference.TargetKind} '{reference.TargetId}'."));
            }
        }
    }

    private static void ValidateRecipe(ContentEntry recipe, ICollection<ContentIssue> issues)
    {
        var steps = recipe.RecipeGraph?.Steps ?? [];
        if (steps.Count == 0)
        {
            issues.Add(new ContentIssue(
                ContentIssueCodes.EmptyRecipe,
                recipe.SourcePath,
                $"Recipe '{recipe.Id}' has no steps."));
            return;
        }

        var stepRegistry = new Dictionary<string, RecipeStepEntry>(StringComparer.Ordinal);
        foreach (var step in steps)
        {
            if (!IsValidId(step.Id))
            {
                issues.Add(new ContentIssue(
                    ContentIssueCodes.InvalidStepId,
                    recipe.SourcePath,
                    $"Recipe '{recipe.Id}' step ID '{step.Id}' must use lower_snake_case."));
                continue;
            }

            if (!stepRegistry.TryAdd(step.Id, step))
            {
                issues.Add(new ContentIssue(
                    ContentIssueCodes.DuplicateStepId,
                    recipe.SourcePath,
                    $"Recipe '{recipe.Id}' defines step '{step.Id}' more than once."));
            }

            if (!IsValidStation(step.Type, step.Station))
            {
                issues.Add(new ContentIssue(
                    ContentIssueCodes.InvalidStation,
                    recipe.SourcePath,
                    $"Recipe '{recipe.Id}' step '{step.Id}' cannot run {step.Type} at {step.Station}."));
            }
        }

        foreach (var step in stepRegistry.Values)
        {
            foreach (var prerequisite in step.PrerequisiteStepIds)
            {
                if (!stepRegistry.ContainsKey(prerequisite))
                {
                    issues.Add(new ContentIssue(
                        ContentIssueCodes.MissingPrerequisite,
                        recipe.SourcePath,
                        $"Recipe '{recipe.Id}' step '{step.Id}' references missing prerequisite '{prerequisite}'."));
                }
            }
        }

        var reachable = FindReachableSteps(stepRegistry);
        foreach (var step in stepRegistry.Values)
        {
            if (!reachable.Contains(step.Id))
            {
                issues.Add(new ContentIssue(
                    ContentIssueCodes.UnreachableStep,
                    recipe.SourcePath,
                    $"Recipe '{recipe.Id}' step '{step.Id}' is unreachable from a root step."));
            }
        }

        if (ContainsCycle(stepRegistry))
        {
            issues.Add(new ContentIssue(
                ContentIssueCodes.RecipeCycle,
                recipe.SourcePath,
                $"Recipe '{recipe.Id}' contains a dependency cycle."));
        }
    }

    private static HashSet<string> FindReachableSteps(IReadOnlyDictionary<string, RecipeStepEntry> steps)
    {
        var reachable = new HashSet<string>(StringComparer.Ordinal);
        var changed = true;
        while (changed)
        {
            changed = false;
            foreach (var step in steps.Values)
            {
                if (reachable.Contains(step.Id))
                {
                    continue;
                }

                if (step.PrerequisiteStepIds.Count == 0 ||
                    step.PrerequisiteStepIds.All(prerequisite =>
                        steps.ContainsKey(prerequisite) && reachable.Contains(prerequisite)))
                {
                    reachable.Add(step.Id);
                    changed = true;
                }
            }
        }

        return reachable;
    }

    private static bool ContainsCycle(IReadOnlyDictionary<string, RecipeStepEntry> steps)
    {
        var indegrees = steps.Keys.ToDictionary(key => key, _ => 0, StringComparer.Ordinal);
        var dependents = steps.Keys.ToDictionary(
            key => key,
            _ => new List<string>(),
            StringComparer.Ordinal);

        foreach (var step in steps.Values)
        {
            foreach (var prerequisite in step.PrerequisiteStepIds.Where(steps.ContainsKey))
            {
                indegrees[step.Id]++;
                dependents[prerequisite].Add(step.Id);
            }
        }

        var available = new Queue<string>(indegrees.Where(pair => pair.Value == 0).Select(pair => pair.Key));
        var visited = 0;
        while (available.Count > 0)
        {
            var current = available.Dequeue();
            visited++;
            foreach (var dependent in dependents[current])
            {
                if (--indegrees[dependent] == 0)
                {
                    available.Enqueue(dependent);
                }
            }
        }

        return visited != steps.Count;
    }

    private static bool IsValidStation(RecipeStepType step, StationType station) => step switch
    {
        RecipeStepType.FetchIngredients => station == StationType.IngredientStorage,
        RecipeStepType.Wash or RecipeStepType.Chop or RecipeStepType.Marinate => station == StationType.PrepStation,
        RecipeStepType.WokCook => station == StationType.WokStation,
        RecipeStepType.ClaypotCook or RecipeStepType.Simmer => station == StationType.ClaypotStation,
        RecipeStepType.Plate or RecipeStepType.Garnish => station == StationType.PassCounter,
        _ => false
    };

    private static bool IsValidId(string? id)
    {
        if (string.IsNullOrWhiteSpace(id) || id[0] is < 'a' or > 'z')
        {
            return false;
        }

        return id.Skip(1).All(character =>
            character is >= 'a' and <= 'z' or >= '0' and <= '9' or '_');
    }
}

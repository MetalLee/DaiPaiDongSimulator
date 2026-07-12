using System.Collections.ObjectModel;
using NightHongKong.Core.Content;
using NightHongKong.DaiPaiDong.Content.Definitions;

namespace NightHongKong.DaiPaiDong.Content;

public sealed record LoadedContentDefinition(string SourcePath, ContentDefinition Definition);

public sealed class ContentCatalog
{
    public ContentCatalog(IEnumerable<LoadedContentDefinition> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);
        Entries = Array.AsReadOnly(entries.ToArray());
        Ingredients = BuildIndex<IngredientDefinition>();
        Recipes = BuildIndex<RecipeDefinition>();
        Customers = BuildIndex<CustomerArchetypeDefinition>();
        Workers = BuildIndex<WorkerDefinition>();
        Perks = BuildIndex<PerkDefinition>();
        Days = BuildIndex<DayDefinition>();
        Difficulties = BuildIndex<DifficultyDefinition>();
    }

    public IReadOnlyList<LoadedContentDefinition> Entries { get; }

    public IReadOnlyDictionary<string, IngredientDefinition> Ingredients { get; }
    public IReadOnlyDictionary<string, RecipeDefinition> Recipes { get; }
    public IReadOnlyDictionary<string, CustomerArchetypeDefinition> Customers { get; }
    public IReadOnlyDictionary<string, WorkerDefinition> Workers { get; }
    public IReadOnlyDictionary<string, PerkDefinition> Perks { get; }
    public IReadOnlyDictionary<string, DayDefinition> Days { get; }
    public IReadOnlyDictionary<string, DifficultyDefinition> Difficulties { get; }

    private IReadOnlyDictionary<string, TDefinition> BuildIndex<TDefinition>()
        where TDefinition : ContentDefinition
    {
        var index = new Dictionary<string, TDefinition>(StringComparer.Ordinal);
        foreach (var entry in Entries)
        {
            if (entry.Definition is TDefinition definition)
            {
                var id = definition.Id ?? string.Empty;
                if (!index.ContainsKey(id))
                {
                    index.Add(id, definition);
                }
            }
        }

        return new ReadOnlyDictionary<string, TDefinition>(index);
    }
}

public sealed record ContentLoadResult(ContentCatalog Catalog, IReadOnlyList<ContentIssue> Issues);

namespace NightHongKong.Core.Content;

public enum ContentKind
{
    Ingredient,
    Recipe,
    CustomerArchetype,
    Worker,
    Perk,
    Day,
    Difficulty
}

public enum RecipeStepType
{
    FetchIngredients,
    Wash,
    Chop,
    Marinate,
    WokCook,
    ClaypotCook,
    Simmer,
    Plate,
    Garnish
}

public enum StationType
{
    IngredientStorage,
    PrepStation,
    WokStation,
    ClaypotStation,
    PassCounter,
    RestaurantTable
}

public enum WorkerRole
{
    Chef,
    Waiter,
    AllRounder
}

public enum StatModifierOperation
{
    Add,
    Multiply,
    Override
}

public sealed record ContentEntry(
    string Id,
    ContentKind Kind,
    string SourcePath,
    IReadOnlyList<ContentReference> References,
    RecipeGraphEntry? RecipeGraph = null);

public sealed record ContentReference(string TargetId, ContentKind TargetKind, string Field);

public sealed record RecipeGraphEntry(IReadOnlyList<RecipeStepEntry> Steps);

public sealed record RecipeStepEntry(
    string Id,
    RecipeStepType Type,
    StationType Station,
    IReadOnlyList<string> PrerequisiteStepIds);

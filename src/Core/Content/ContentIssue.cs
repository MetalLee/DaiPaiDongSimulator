namespace NightHongKong.Core.Content;

public enum ContentIssueSeverity
{
    Warning,
    Error
}

public sealed record ContentIssue(
    string Code,
    string Path,
    string Message,
    ContentIssueSeverity Severity = ContentIssueSeverity.Error);

public static class ContentIssueCodes
{
    public const string InvalidId = "CONTENT_INVALID_ID";
    public const string DuplicateId = "CONTENT_DUPLICATE_ID";
    public const string MissingReference = "CONTENT_MISSING_REFERENCE";
    public const string LoadFailed = "CONTENT_LOAD_FAILED";
    public const string UnsupportedResource = "CONTENT_UNSUPPORTED_RESOURCE";
    public const string InvalidNestedResource = "CONTENT_INVALID_NESTED_RESOURCE";
    public const string EmptyRecipe = "RECIPE_EMPTY";
    public const string DuplicateStepId = "RECIPE_DUPLICATE_STEP_ID";
    public const string InvalidStepId = "RECIPE_INVALID_STEP_ID";
    public const string MissingPrerequisite = "RECIPE_MISSING_PREREQUISITE";
    public const string InvalidStation = "RECIPE_INVALID_STATION";
    public const string RecipeCycle = "RECIPE_CYCLE";
    public const string UnreachableStep = "RECIPE_UNREACHABLE_STEP";
}

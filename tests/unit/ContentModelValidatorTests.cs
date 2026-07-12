using NightHongKong.Core.Content;
using Xunit;

namespace NightHongKong.Core.Tests;

public sealed class ContentModelValidatorTests
{
    [Fact]
    public void Validate_WithCompleteReferencesAndAcyclicRecipe_ReturnsNoErrors()
    {
        var entries = new[]
        {
            Entry("difficulty_standard", ContentKind.Difficulty, "difficulty/standard.tres"),
            Entry(
                "day_01",
                ContentKind.Day,
                "day/day_01.tres",
                [new ContentReference("difficulty_standard", ContentKind.Difficulty, "DifficultyId")]),
            Entry("ingredient_beef", ContentKind.Ingredient, "ingredients/beef.tres"),
            Recipe(
                "recipe_test_wok",
                [new ContentReference("ingredient_beef", ContentKind.Ingredient, "Ingredients[0]")],
                [
                    Step("fetch", RecipeStepType.FetchIngredients, StationType.IngredientStorage),
                    Step("chop", RecipeStepType.Chop, StationType.PrepStation, "fetch"),
                    Step("cook", RecipeStepType.WokCook, StationType.WokStation, "chop"),
                    Step("plate", RecipeStepType.Plate, StationType.PassCounter, "cook")
                ])
        };

        var issues = ContentModelValidator.Validate(entries);

        Assert.DoesNotContain(issues, issue => issue.Severity == ContentIssueSeverity.Error);
    }

    [Fact]
    public void Validate_WithDuplicateGlobalId_ReportsBothSourcePaths()
    {
        var entries = new[]
        {
            Entry("shared_id", ContentKind.Ingredient, "ingredients/first.tres"),
            Entry("shared_id", ContentKind.Difficulty, "difficulty/second.tres")
        };

        var issue = Assert.Single(ContentModelValidator.Validate(entries), issue => issue.Code == ContentIssueCodes.DuplicateId);

        Assert.Contains("ingredients/first.tres", issue.Message, StringComparison.Ordinal);
        Assert.Equal("difficulty/second.tres", issue.Path);
    }

    [Fact]
    public void Validate_WithMissingCrossReference_ReportsFieldAndTarget()
    {
        var entries = new[]
        {
            Entry(
                "day_01",
                ContentKind.Day,
                "day/day_01.tres",
                [new ContentReference("difficulty_missing", ContentKind.Difficulty, "DifficultyId")])
        };

        var issue = Assert.Single(ContentModelValidator.Validate(entries), issue => issue.Code == ContentIssueCodes.MissingReference);

        Assert.Equal("day/day_01.tres", issue.Path);
        Assert.Contains("DifficultyId", issue.Message, StringComparison.Ordinal);
        Assert.Contains("difficulty_missing", issue.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Validate_WithRecipeStepAtWrongStation_ReportsStepAndStation()
    {
        var entries = new[]
        {
            Recipe(
                "recipe_wrong_station",
                [],
                [Step("cook", RecipeStepType.WokCook, StationType.PrepStation)])
        };

        var issue = Assert.Single(ContentModelValidator.Validate(entries), issue => issue.Code == ContentIssueCodes.InvalidStation);

        Assert.Contains("cook", issue.Message, StringComparison.Ordinal);
        Assert.Contains(nameof(StationType.PrepStation), issue.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Validate_WithRecipeCycle_ReportsCycle()
    {
        var entries = new[]
        {
            Recipe(
                "recipe_cycle",
                [],
                [
                    Step("a", RecipeStepType.Chop, StationType.PrepStation, "b"),
                    Step("b", RecipeStepType.Marinate, StationType.PrepStation, "a")
                ])
        };

        Assert.Contains(
            ContentModelValidator.Validate(entries),
            issue => issue.Code == ContentIssueCodes.RecipeCycle);
    }

    [Fact]
    public void Validate_WithMissingPrerequisite_ReportsMissingAndUnreachableStep()
    {
        var entries = new[]
        {
            Recipe(
                "recipe_unreachable",
                [],
                [Step("plate", RecipeStepType.Plate, StationType.PassCounter, "missing_step")])
        };

        var issues = ContentModelValidator.Validate(entries);

        Assert.Contains(issues, issue => issue.Code == ContentIssueCodes.MissingPrerequisite);
        Assert.Contains(issues, issue => issue.Code == ContentIssueCodes.UnreachableStep);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Bad Id")]
    [InlineData("Recipe.MixedCase")]
    public void Validate_WithInvalidContentId_ReportsInvalidId(string id)
    {
        var entries = new[] { Entry(id, ContentKind.Ingredient, "ingredients/invalid.tres") };

        Assert.Contains(
            ContentModelValidator.Validate(entries),
            issue => issue.Code == ContentIssueCodes.InvalidId);
    }

    private static ContentEntry Entry(
        string id,
        ContentKind kind,
        string path,
        IReadOnlyList<ContentReference>? references = null) =>
        new(id, kind, path, references ?? []);

    private static ContentEntry Recipe(
        string id,
        IReadOnlyList<ContentReference> references,
        IReadOnlyList<RecipeStepEntry> steps) =>
        new(id, ContentKind.Recipe, $"recipes/{id}.tres", references, new RecipeGraphEntry(steps));

    private static RecipeStepEntry Step(
        string id,
        RecipeStepType type,
        StationType station,
        params string[] prerequisites) =>
        new(id, type, station, prerequisites);
}

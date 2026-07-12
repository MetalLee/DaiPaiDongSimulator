using Godot;
using NightHongKong.Core.Content;
using NightHongKong.DaiPaiDong.Content;
using NightHongKong.DaiPaiDong.Content.Definitions;

namespace NightHongKong.DaiPaiDong.Tests.Scenes;

public partial class ContentResourceSmokeTests : Node
{
    public override void _Ready()
    {
        try
        {
            var ingredient = new IngredientDefinition { Id = "ingredient_test", DisplayName = "Test Ingredient" };
            var recipe = new RecipeDefinition
            {
                Id = "recipe_test",
                DisplayName = "Test Recipe",
                Ingredients =
                [
                    new RecipeIngredientRequirement { IngredientId = ingredient.Id, Amount = 1 }
                ],
                Steps =
                [
                    new RecipeStepDefinition
                    {
                        StepId = "fetch",
                        StepType = RecipeStepType.FetchIngredients,
                        Station = StationType.IngredientStorage
                    },
                    new RecipeStepDefinition
                    {
                        StepId = "plate",
                        StepType = RecipeStepType.Plate,
                        Station = StationType.PassCounter,
                        PrerequisiteStepIds = ["fetch"]
                    }
                ]
            };

            var catalog = new ContentCatalog(
            [
                new LoadedContentDefinition("res://fixture/ingredient.tres", ingredient),
                new LoadedContentDefinition("res://fixture/recipe.tres", recipe)
            ]);
            Require(ContentValidator.Validate(catalog).Count == 0, "Valid Resource catalog was rejected.");
            Require(catalog.Ingredients.ContainsKey(ingredient.Id), "Ingredient index is missing its definition.");
            Require(catalog.Recipes.ContainsKey(recipe.Id), "Recipe index is missing its definition.");

            var invalidRecipe = new RecipeDefinition
            {
                Id = "recipe_invalid_nested",
                Ingredients = [null!],
                Steps = recipe.Steps
            };
            var invalidCatalog = new ContentCatalog(
            [
                new LoadedContentDefinition("res://fixture/invalid_recipe.tres", invalidRecipe)
            ]);
            Require(
                ContentValidator.Validate(invalidCatalog)
                    .Any(issue => issue.Code == ContentIssueCodes.InvalidNestedResource),
                "Null nested Resource was not reported as a validation issue.");

            Resource[] remainingDefinitions =
            [
                new CustomerArchetypeDefinition(),
                new WorkerDefinition(),
                new PerkDefinition(),
                new StatModifierDefinition(),
                new DayDefinition(),
                new DifficultyDefinition()
            ];
            Require(remainingDefinitions.All(resource => resource is not null), "A required Resource type could not instantiate.");

            GD.Print("[CONTENT_RESOURCE_SMOKE] PASS: definitions, nested recipe graph and typed catalog");
            GetTree().Quit(0);
        }
        catch (Exception exception)
        {
            GD.PushError($"[CONTENT_RESOURCE_SMOKE] FAIL: {exception}");
            GetTree().Quit(1);
        }
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }
}

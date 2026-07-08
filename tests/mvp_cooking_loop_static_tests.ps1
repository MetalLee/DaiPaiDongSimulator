$ErrorActionPreference = "Stop"

function Assert-True($condition, $message) {
	if (-not $condition) {
		throw $message
	}
}

function Read-Utf8($path) {
	return Get-Content -Raw -Encoding UTF8 $path
}

$ingredients = Get-Content -Raw -Encoding UTF8 "data\ingredients.json" | ConvertFrom-Json
$ingredientById = @{}
foreach ($ingredient in $ingredients) {
	$ingredientById[$ingredient.id] = $ingredient
	Assert-True ($ingredient.PSObject.Properties.Name -contains "requires_prep") "Ingredient '$($ingredient.id)' is missing requires_prep."
}

Assert-True ($ingredientById["rice"].requires_prep -eq $false) "Rice must not require prep."
Assert-True ($ingredientById["rice_noodle"].requires_prep -eq $false) "Rice noodle must not require prep."
Assert-True ($ingredientById["beef"].requires_prep -eq $true) "Beef must require prep."

$recipeDatabase = Read-Utf8 "scripts\autoload\RecipeDatabase.gd"
Assert-True ($recipeDatabase -match "func ingredient_requires_prep\(ingredient_id: String\) -> bool:") "RecipeDatabase must expose ingredient_requires_prep()."

$player = Read-Utf8 "scripts\actors\Player.gd"
Assert-True ($player -match "signal hotbar_changed") "Player must emit hotbar_changed."
Assert-True ($player -match "var hotbar_slots") "Player must store hotbar_slots."
Assert-True ($player -match "func _ready\(\) -> void:") "Player must initialize default hotbar in _ready()."
Assert-True ($player -match "func _initialize_default_hotbar\(\) -> void:") "Player must expose default hotbar initialization."
Assert-True ($player -match "func set_hotbar_slot\(index: int, ingredient_id: String\) -> void:") "Player must expose set_hotbar_slot()."
Assert-True ($player -match "func select_hotbar_slot\(index: int\) -> void:") "Player must expose select_hotbar_slot()."
Assert-True ($player -match "func return_unprepped_ingredient\(\) -> bool:") "Player must expose return_unprepped_ingredient()."
Assert-True ($player -match 'Input\.is_action_just_pressed\("return_ingredient"\)') "Player must handle R return_ingredient."
Assert-True ($player -match 'Input\.is_action_just_pressed\("open_ingredient_cabinet"\)') "Player must handle B open_ingredient_cabinet."

for ($index = 0; $index -lt 8; $index += 1) {
	Assert-True ($player -match "hotbar_slots\[index\] = String\(RecipeDatabase\.ingredients\[index\]\[`"id`"\]\)") "Player must fill hotbar from ingredients.json order."
}

$cookingStation = Read-Utf8 "scripts\stations\CookingStation.gd"
Assert-True ($cookingStation -match "var inserted_ingredients") "CookingStation must store inserted ingredients."
Assert-True ($cookingStation -match "var cooked_dish") "CookingStation must store cooked dish for manual pickup."
Assert-True ($cookingStation -match "func clear_inserted_ingredients\(player\) -> void:") "CookingStation must expose clear_inserted_ingredients()."
Assert-True ($cookingStation -match "func try_discard_from_player\(player\) -> bool:") "CookingStation must expose try_discard_from_player()."
Assert-True ($cookingStation -notmatch "serve_station\.add_dish") "CookingStation must not auto-send cooked dishes to ServeStation."

$tableStation = Read-Utf8 "scripts\stations\TableStation.gd"
Assert-True ($tableStation -match 'held_dish\["recipe_id"\]\s*!=\s*order\["recipe_id"\]') "TableStation must reject dishes by recipe_id mismatch."
Assert-True ($tableStation -notmatch 'held_dish\["order_id"\]\s*!=\s*order\["id"\]') "TableStation must not bind serving to the original order_id."

$hud = Read-Utf8 "scripts\ui\Hud.gd"
Assert-True ($hud -match "func open_ingredient_cabinet\(\) -> void:") "Hud must expose open_ingredient_cabinet()."
Assert-True ($hud -match "func close_ingredient_cabinet\(\) -> void:") "Hud must expose close_ingredient_cabinet()."

$project = Read-Utf8 "project.godot"
foreach ($action in @("hotbar_1", "hotbar_2", "hotbar_3", "hotbar_4", "hotbar_5", "hotbar_6", "hotbar_7", "hotbar_8", "return_ingredient", "discard_cookware", "open_ingredient_cabinet")) {
	Assert-True ($project -match "$action=") "project.godot must define input action $action."
}

$mainScene = Read-Utf8 "scenes\Main.tscn"
Assert-True ($mainScene -notmatch "IngredientStation") "Main scene must not show or instantiate IngredientStation."

$readme = Read-Utf8 "README.md"
Assert-True ($readme -match "1-8") "README must document hotbar keys."
Assert-True ($readme -match "B") "README must document B opening the ingredient cabinet."
Assert-True ($readme -match "R") "README must document ingredient return."
Assert-True ($readme -match "F") "README must document cookware clearing."

$design = Read-Utf8 "design\GAME_DESIGN.md"
Assert-True ($design -match "1-8") "Design doc must describe the hotbar."
Assert-True ($design -match "R") "Design doc must describe ingredient return."
Assert-True ($design -match "F") "Design doc must describe cookware clearing."

Write-Host "MVP cooking loop static tests passed."

extends Node

var recipes: Array = []
var recipes_by_id: Dictionary = {}
var ingredients: Array = []
var ingredients_by_id: Dictionary = {}


func _ready() -> void:
	load_data()


func load_data() -> void:
	recipes = _load_json_array("res://data/recipes.json")
	ingredients = _load_json_array("res://data/ingredients.json")
	recipes_by_id.clear()
	ingredients_by_id.clear()
	for recipe in recipes:
		recipes_by_id[recipe["id"]] = recipe
	for ingredient in ingredients:
		ingredients_by_id[ingredient["id"]] = ingredient


func get_recipe(recipe_id: String) -> Dictionary:
	return recipes_by_id.get(recipe_id, {})


func get_recipes_for_station(station_id: String) -> Array:
	var result: Array = []
	for recipe in recipes:
		if recipe.get("station", "") == station_id:
			result.append(recipe)
	return result


func get_ingredient_name(ingredient_id: String) -> String:
	return ingredients_by_id.get(ingredient_id, {}).get("name", ingredient_id)


func ingredient_requires_prep(ingredient_id: String) -> bool:
	return bool(ingredients_by_id.get(ingredient_id, {}).get("requires_prep", true))


func _load_json_array(path: String) -> Array:
	var file := FileAccess.open(path, FileAccess.READ)
	if file == null:
		push_error("Cannot open JSON data: %s" % path)
		return []
	var parsed = JSON.parse_string(file.get_as_text())
	if parsed is Array:
		return parsed
	push_error("JSON data must be an array: %s" % path)
	return []

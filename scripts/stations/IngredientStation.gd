extends Station


func _ready() -> void:
	station_id = "ingredients"
	display_name = "食材柜"


func interact(player) -> void:
	if player.held_dish != null:
		return
	if player.held_ingredient != "":
		player.set_status("已拿着 %s" % RecipeDatabase.get_ingredient_name(player.held_ingredient))
		return
	var ingredient_id := _find_needed_ingredient()
	if ingredient_id == "":
		ingredient_id = RecipeDatabase.ingredients.pick_random()["id"]
	player.held_ingredient = ingredient_id
	player.held_ingredient_prepped = false
	player.refresh_hud()
	player.set_status("取得 %s" % RecipeDatabase.get_ingredient_name(ingredient_id))


func _find_needed_ingredient() -> String:
	for order in OrderManager.get_active_orders():
		if order["state"] != "waiting":
			continue
		var recipe := RecipeDatabase.get_recipe(order["recipe_id"])
		for ingredient_id in recipe.get("ingredients", []):
			return ingredient_id
	return ""

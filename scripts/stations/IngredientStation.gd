extends Station


func _ready() -> void:
	station_id = "ingredients"
	display_name = "食材柜"


func interact(player) -> void:
	var hud := get_tree().get_first_node_in_group("hud")
	if hud == null or not hud.has_method("open_ingredient_cabinet"):
		return
	hud.open_ingredient_cabinet()
	player.set_status("打开食材柜")


func _find_needed_ingredient() -> String:
	for order in OrderManager.get_active_orders():
		if order["state"] != "waiting":
			continue
		var recipe := RecipeDatabase.get_recipe(order["recipe_id"])
		for ingredient_id in recipe.get("ingredients", []):
			return ingredient_id
	return ""

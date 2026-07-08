extends Station
class_name CookingStation

@export var cook_station_id: String = "wok"
@export var cook_speed_multiplier: float = 1.0

var is_cooking := false
var current_order_id := ""
var current_recipe: Dictionary = {}
var cook_elapsed := 0.0
var cook_target := 1.0
var wok_heat := 0
var inserted_ingredients: Array[String] = []
var cooked_dish = null

@onready var progress_bar: ProgressBar = $ProgressBar


func _process(delta: float) -> void:
	if not is_cooking:
		return
	cook_elapsed += delta * cook_speed_multiplier
	progress_bar.value = cook_elapsed / cook_target * 100.0
	if Input.is_action_just_pressed("cook_action") and cook_station_id == "wok":
		wok_heat += 1
		cook_elapsed += 0.35
	if cook_elapsed >= cook_target:
		_finish_cooking()


func interact(player) -> void:
	if cooked_dish != null:
		_pick_up_cooked_dish(player)
		return
	if is_cooking:
		player.set_status("烹饪中 Space 加速")
		return
	if player.held_dish != null:
		player.set_status("先把菜送到餐桌")
		return
	if player.held_ingredient == "":
		player.set_status("手持食材后按 E 投入%s" % display_name)
		return
	if RecipeDatabase.ingredient_requires_prep(player.held_ingredient) and not player.held_ingredient_prepped:
		player.set_status("%s 需要先切配" % RecipeDatabase.get_ingredient_name(player.held_ingredient))
		return
	inserted_ingredients.append(player.held_ingredient)
	var ingredient_name := RecipeDatabase.get_ingredient_name(player.held_ingredient)
	player.held_ingredient = ""
	player.held_ingredient_prepped = false
	player.refresh_hud()
	if _try_start_matching_order(player):
		return
	player.set_status("投入 %s，可按 F 清空厨具" % ingredient_name)


func clear_inserted_ingredients(player) -> void:
	if is_cooking:
		player.set_status("烹饪中不能清空")
		return
	if cooked_dish != null:
		player.set_status("熟菜不能用 F 丢弃")
		return
	if inserted_ingredients.is_empty():
		player.set_status("%s 中没有食材" % display_name)
		return
	inserted_ingredients.clear()
	player.set_status("已清空%s食材" % display_name)


func try_discard_from_player(player) -> bool:
	clear_inserted_ingredients(player)
	return true


func _finish_cooking() -> void:
	is_cooking = false
	progress_bar.visible = false
	OrderManager.mark_ready(current_order_id)
	cooked_dish = {
		"order_id": current_order_id,
		"recipe_id": current_recipe["id"],
		"recipe_name": current_recipe["name"],
		"table_id": OrderManager.get_order(current_order_id)["table_id"]
	}
	current_order_id = ""
	current_recipe = {}


func _try_start_matching_order(player) -> bool:
	var order := _find_matching_waiting_order()
	if order.is_empty():
		return false
	var recipe := RecipeDatabase.get_recipe(order["recipe_id"])
	current_order_id = order["id"]
	current_recipe = recipe
	cook_target = float(recipe.get("cook_time", 5.0))
	cook_elapsed = 0.0
	wok_heat = 0
	inserted_ingredients.clear()
	is_cooking = true
	progress_bar.visible = true
	progress_bar.value = 0
	OrderManager.mark_cooking(order["id"])
	player.set_status("开始制作 %s" % recipe["name"])
	return true


func _find_matching_waiting_order() -> Dictionary:
	for order in OrderManager.get_active_orders():
		if order["state"] != "waiting" or order["station"] != cook_station_id:
			continue
		var recipe := RecipeDatabase.get_recipe(order["recipe_id"])
		if _ingredients_match(recipe.get("ingredients", []), inserted_ingredients):
			return order
	return {}


func _ingredients_match(required: Array, current: Array) -> bool:
	if required.size() != current.size():
		return false
	var required_counts := {}
	for ingredient_id in required:
		required_counts[ingredient_id] = int(required_counts.get(ingredient_id, 0)) + 1
	var current_counts := {}
	for ingredient_id in current:
		current_counts[ingredient_id] = int(current_counts.get(ingredient_id, 0)) + 1
	return required_counts == current_counts


func _pick_up_cooked_dish(player) -> void:
	if player.held_dish != null or player.held_ingredient != "":
		player.set_status("先腾出双手")
		return
	player.held_dish = cooked_dish
	cooked_dish = null
	player.refresh_hud()
	player.set_status("拿起 %s" % player.held_dish["recipe_name"])

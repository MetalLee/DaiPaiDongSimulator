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
	if is_cooking:
		player.set_status("烹饪中 Space 加速")
		return
	var order := OrderManager.find_waiting_order_for_station(cook_station_id)
	if order.is_empty():
		player.set_status("没有%s订单" % display_name)
		return
	if not player.held_ingredient_prepped:
		player.set_status("先取食材并切配")
		return
	var recipe := RecipeDatabase.get_recipe(order["recipe_id"])
	current_order_id = order["id"]
	current_recipe = recipe
	cook_target = float(recipe.get("cook_time", 5.0))
	cook_elapsed = 0.0
	wok_heat = 0
	is_cooking = true
	progress_bar.visible = true
	progress_bar.value = 0
	player.held_ingredient = ""
	player.held_ingredient_prepped = false
	player.refresh_hud()
	OrderManager.mark_cooking(order["id"])
	player.set_status("开始制作 %s" % recipe["name"])


func _finish_cooking() -> void:
	is_cooking = false
	progress_bar.visible = false
	OrderManager.mark_ready(current_order_id)
	var serve_station := get_tree().get_first_node_in_group("serve_station")
	if serve_station != null:
		serve_station.add_dish({
			"order_id": current_order_id,
			"recipe_id": current_recipe["id"],
			"recipe_name": current_recipe["name"],
			"table_id": OrderManager.get_order(current_order_id)["table_id"]
		})
	current_order_id = ""
	current_recipe = {}

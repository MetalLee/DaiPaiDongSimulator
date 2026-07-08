extends Station

var ready_dishes: Array = []

@onready var count_label: Label = $CountLabel


func _ready() -> void:
	add_to_group("serve_station")
	station_id = "serve"
	display_name = "出餐口"
	_update_label()


func add_dish(dish: Dictionary) -> void:
	ready_dishes.append(dish)
	_update_label()


func interact(player) -> void:
	if player.held_dish != null:
		player.set_status("去 %d 号桌上菜" % player.held_dish["table_id"])
		return
	if ready_dishes.is_empty():
		player.set_status("暂无出餐")
		return
	player.held_dish = ready_dishes.pop_front()
	player.refresh_hud()
	player.set_status("拿起 %s" % player.held_dish["recipe_name"])
	_update_label()


func get_prompt() -> String:
	if ready_dishes.is_empty():
		return "E 出餐口"
	return "E 取餐 x%d" % ready_dishes.size()


func _update_label() -> void:
	if count_label != null:
		count_label.text = "出餐: %d" % ready_dishes.size()

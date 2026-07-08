extends CookingStation


func _ready() -> void:
	station_id = "wok"
	cook_station_id = "wok"
	display_name = "炒锅"
	cook_speed_multiplier = 1.0
	progress_bar.visible = false


func get_prompt() -> String:
	if cooked_dish != null:
		return "E 取菜"
	if is_cooking:
		return "Space 镬气"
	return "E 炒锅"

extends CookingStation


func _ready() -> void:
	station_id = "claypot"
	cook_station_id = "claypot"
	display_name = "砂锅"
	cook_speed_multiplier = 0.95
	progress_bar.visible = false


func get_prompt() -> String:
	if cooked_dish != null:
		return "E 取菜"
	return "E 砂锅"

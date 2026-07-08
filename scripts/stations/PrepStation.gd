extends Station

var is_prepping := false


func _ready() -> void:
	station_id = "prep"
	display_name = "切配台"


func interact(player) -> void:
	if is_prepping:
		return
	if player.held_ingredient == "":
		player.set_status("需要先拿食材")
		return
	if not RecipeDatabase.ingredient_requires_prep(player.held_ingredient):
		player.set_status("%s 无需切配" % RecipeDatabase.get_ingredient_name(player.held_ingredient))
		return
	if player.held_ingredient_prepped:
		player.set_status("食材已切配")
		return
	is_prepping = true
	player.lock_interaction = true
	player.set_status("切配中...")
	await get_tree().create_timer(1.0).timeout
	player.held_ingredient_prepped = true
	player.lock_interaction = false
	is_prepping = false
	player.refresh_hud()
	player.set_status("切配完成")

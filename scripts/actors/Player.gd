extends CharacterBody2D

@export var speed: float = 260.0

var held_dish = null
var held_ingredient: String = ""
var held_ingredient_prepped: bool = false
var lock_interaction := false

@onready var prompt_label: Label = $PromptLabel
@onready var status_label: Label = $StatusLabel


func _physics_process(_delta: float) -> void:
	var direction := Input.get_axis("move_left", "move_right")
	velocity.x = direction * speed
	velocity.y = 0
	move_and_slide()
	global_position.x = clampf(global_position.x, 30.0, 1230.0)
	_update_prompt()
	if Input.is_action_just_pressed("interact") and not lock_interaction:
		var station: Station = _nearest_station()
		if station != null:
			station.interact(self)


func refresh_hud() -> void:
	get_tree().call_group("hud", "refresh_all")


func get_held_text() -> String:
	if held_dish != null:
		return held_dish["recipe_name"]
	if held_ingredient != "":
		var suffix := "（已切配）" if held_ingredient_prepped else ""
		return RecipeDatabase.get_ingredient_name(held_ingredient) + suffix
	return "无"


func set_status(text: String) -> void:
	status_label.text = text
	status_label.visible = true
	await get_tree().create_timer(1.4).timeout
	if status_label.text == text:
		status_label.visible = false


func _update_prompt() -> void:
	var station: Station = _nearest_station()
	if station == null:
		prompt_label.visible = false
		return
	prompt_label.text = station.get_prompt()
	prompt_label.visible = true


func _nearest_station() -> Station:
	var nearest: Station = null
	var nearest_distance := INF
	for station in get_tree().get_nodes_in_group("stations"):
		if not station.can_interact(self):
			continue
		var distance := global_position.distance_to(station.global_position)
		if distance < nearest_distance:
			nearest = station
			nearest_distance = distance
	return nearest

extends CharacterBody2D

signal held_item_changed
signal hotbar_changed

@export var speed: float = 260.0

var held_dish = null
var held_ingredient: String = ""
var held_ingredient_prepped: bool = false
var lock_interaction := false
var hotbar_slots: Array[String] = ["", "", "", "", "", "", "", ""]
var selected_hotbar_index := -1

@onready var prompt_label: Label = $PromptLabel
@onready var status_label: Label = $StatusLabel


func _ready() -> void:
	_initialize_default_hotbar()


func _physics_process(_delta: float) -> void:
	_handle_hotbar_input()
	_handle_cabinet_input()
	_handle_return_input()
	_handle_discard_input()
	var direction := Input.get_axis("move_left", "move_right")
	velocity.x = direction * speed
	velocity.y = 0
	move_and_slide()
	global_position.x = clampf(global_position.x, 30.0, 1890.0)
	_update_prompt()
	if Input.is_action_just_pressed("interact") and not lock_interaction:
		var station: Station = _nearest_station()
		if station != null:
			station.interact(self)


func refresh_hud() -> void:
	held_item_changed.emit()
	hotbar_changed.emit()
	get_tree().call_group("hud", "refresh_all")


func get_held_text() -> String:
	if held_dish != null:
		return held_dish["recipe_name"]
	if held_ingredient != "":
		var suffix := "（已切配）" if held_ingredient_prepped else ""
		return RecipeDatabase.get_ingredient_name(held_ingredient) + suffix
	return "无"


func set_hotbar_slot(index: int, ingredient_id: String) -> void:
	if index < 0 or index >= hotbar_slots.size():
		return
	hotbar_slots[index] = ingredient_id
	hotbar_changed.emit()
	refresh_hud()


func select_hotbar_slot(index: int) -> void:
	if index < 0 or index >= hotbar_slots.size():
		return
	if held_dish != null:
		set_status("先把菜送到餐桌")
		return
	if held_ingredient != "" and held_ingredient_prepped:
		set_status("已切配食材不能换手")
		return
	var ingredient_id := hotbar_slots[index]
	if ingredient_id == "":
		set_status("%d 号快捷栏为空" % (index + 1))
		return
	selected_hotbar_index = index
	held_ingredient = ingredient_id
	held_ingredient_prepped = false
	held_item_changed.emit()
	refresh_hud()
	set_status("手持 %s" % RecipeDatabase.get_ingredient_name(ingredient_id))


func return_unprepped_ingredient() -> bool:
	if held_dish != null:
		set_status("菜品不能返还食材柜")
		return false
	if held_ingredient == "":
		set_status("没有可返还的食材")
		return false
	if held_ingredient_prepped:
		set_status("已切配食材不能返还")
		return false
	var ingredient_name := RecipeDatabase.get_ingredient_name(held_ingredient)
	held_ingredient = ""
	held_ingredient_prepped = false
	held_item_changed.emit()
	refresh_hud()
	set_status("返还 %s" % ingredient_name)
	return true


func _initialize_default_hotbar() -> void:
	var slot_count := mini(hotbar_slots.size(), RecipeDatabase.ingredients.size())
	for index in range(slot_count):
		hotbar_slots[index] = String(RecipeDatabase.ingredients[index]["id"])
	hotbar_changed.emit()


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


func _handle_hotbar_input() -> void:
	for index in range(hotbar_slots.size()):
		if Input.is_action_just_pressed("hotbar_%d" % (index + 1)):
			select_hotbar_slot(index)
			return


func _handle_cabinet_input() -> void:
	if not Input.is_action_just_pressed("open_ingredient_cabinet"):
		return
	var hud := get_tree().get_first_node_in_group("hud")
	if hud != null and hud.has_method("open_ingredient_cabinet"):
		hud.open_ingredient_cabinet()
		set_status("打开食材柜")


func _handle_return_input() -> void:
	if Input.is_action_just_pressed("return_ingredient"):
		return_unprepped_ingredient()


func _handle_discard_input() -> void:
	if not Input.is_action_just_pressed("discard_cookware"):
		return
	var station: Station = _nearest_station()
	if station != null and station.has_method("try_discard_from_player"):
		if station.try_discard_from_player(self):
			return
	set_status("靠近厨具可清空食材")

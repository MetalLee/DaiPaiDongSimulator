extends CanvasLayer

const ORDER_CARD_SCENE := preload("res://scenes/ui/OrderCard.tscn")

@onready var day_label: Label = $TopBar/DayPanel/Margin/DayLabel
@onready var money_label: Label = $TopBar/MoneyPanel/Margin/MoneyLabel
@onready var reputation_label: Label = $TopBar/ReputationPanel/Margin/ReputationLabel
@onready var orders_box: HBoxContainer = $TopBar/OrdersPanel/Margin/OrdersBox
@onready var level_label: Label = $BottomBar/LevelPanel/Margin/LevelLabel
@onready var held_label: Label = $BottomBar/HeldPanel/Margin/HeldLabel
@onready var shortcut_label: Label = $BottomBar/ShortcutPanel/Margin/ShortcutLabel

var cabinet_panel: PanelContainer
var cabinet_ingredient_box: GridContainer
var cabinet_slot_box: HBoxContainer
var selected_cabinet_ingredient := ""

func _ready() -> void:
	add_to_group("hud")
	OrderManager.orders_changed.connect(_refresh_orders)
	GameState.money_changed.connect(_refresh_state)
	GameState.reputation_changed.connect(_refresh_state)
	_build_ingredient_cabinet()
	var player := get_tree().get_first_node_in_group("player")
	if player != null:
		player.held_item_changed.connect(_refresh_state)
		player.hotbar_changed.connect(_refresh_hotbar)
	refresh_all()


func refresh_all() -> void:
	_refresh_state()
	_refresh_orders()
	_refresh_hotbar()


func open_ingredient_cabinet() -> void:
	if cabinet_panel == null:
		return
	selected_cabinet_ingredient = ""
	cabinet_panel.visible = true
	_refresh_cabinet_buttons()


func close_ingredient_cabinet() -> void:
	if cabinet_panel != null:
		cabinet_panel.visible = false


func _refresh_state() -> void:
	day_label.text = "第 %d 日\n%s" % [GameState.day, GameState.time_text]
	money_label.text = "金钱：$%d" % GameState.money
	reputation_label.text = "声誉等级：%d  EXP %d" % [GameState.reputation_level, GameState.reputation_exp]
	level_label.text = "Lv.%d" % GameState.reputation_level
	var player := get_tree().get_first_node_in_group("player")
	held_label.text = "当前手持：%s" % (player.get_held_text() if player != null else "无")


func _refresh_hotbar() -> void:
	var player := get_tree().get_first_node_in_group("player")
	if player == null:
		shortcut_label.text = "快捷栏：未连接玩家"
		return
	var parts: Array[String] = []
	for index in range(player.hotbar_slots.size()):
		var ingredient_id: String = player.hotbar_slots[index]
		var slot_name := "空" if ingredient_id == "" else RecipeDatabase.get_ingredient_name(ingredient_id)
		var selected := "*" if index == player.selected_hotbar_index else ""
		parts.append("%d:%s%s" % [index + 1, selected, slot_name])
	shortcut_label.text = "快捷栏：%s | R 返还未切配  F 清空厨具" % "  ".join(parts)
	if cabinet_panel != null and cabinet_panel.visible:
		_refresh_cabinet_buttons()


func _refresh_orders() -> void:
	for child in orders_box.get_children():
		child.queue_free()
	for order in OrderManager.get_active_orders():
		var card := ORDER_CARD_SCENE.instantiate()
		orders_box.add_child(card)
		card.set_order(order)


func _build_ingredient_cabinet() -> void:
	cabinet_panel = PanelContainer.new()
	cabinet_panel.name = "IngredientCabinetPanel"
	cabinet_panel.visible = false
	cabinet_panel.offset_left = 260.0
	cabinet_panel.offset_top = 130.0
	cabinet_panel.offset_right = 1020.0
	cabinet_panel.offset_bottom = 510.0
	add_child(cabinet_panel)

	var margin := MarginContainer.new()
	margin.add_theme_constant_override("margin_left", 14)
	margin.add_theme_constant_override("margin_top", 12)
	margin.add_theme_constant_override("margin_right", 14)
	margin.add_theme_constant_override("margin_bottom", 12)
	cabinet_panel.add_child(margin)

	var root := VBoxContainer.new()
	root.add_theme_constant_override("separation", 10)
	margin.add_child(root)

	var title := Label.new()
	title.text = "食材柜：先点食材，再点下方 1-8 槽位分配"
	root.add_child(title)

	cabinet_ingredient_box = GridContainer.new()
	cabinet_ingredient_box.columns = 3
	root.add_child(cabinet_ingredient_box)

	var slot_title := Label.new()
	slot_title.text = "快捷栏"
	root.add_child(slot_title)

	cabinet_slot_box = HBoxContainer.new()
	cabinet_slot_box.add_theme_constant_override("separation", 8)
	root.add_child(cabinet_slot_box)

	var close_button := Button.new()
	close_button.text = "关闭"
	close_button.pressed.connect(close_ingredient_cabinet)
	root.add_child(close_button)

	_refresh_cabinet_buttons()


func _refresh_cabinet_buttons() -> void:
	if cabinet_ingredient_box == null or cabinet_slot_box == null:
		return
	for child in cabinet_ingredient_box.get_children():
		child.queue_free()
	for ingredient in RecipeDatabase.ingredients:
		var button := Button.new()
		var ingredient_id: String = ingredient["id"]
		var prep_text := "需切配" if RecipeDatabase.ingredient_requires_prep(ingredient_id) else "免切配"
		button.text = "%s x%d\n%s" % [ingredient["name"], int(ingredient.get("count", 0)), prep_text]
		button.toggle_mode = true
		button.button_pressed = ingredient_id == selected_cabinet_ingredient
		button.custom_minimum_size = Vector2(170.0, 54.0)
		button.pressed.connect(_select_cabinet_ingredient.bind(ingredient_id))
		cabinet_ingredient_box.add_child(button)

	for child in cabinet_slot_box.get_children():
		child.queue_free()
	var player := get_tree().get_first_node_in_group("player")
	for index in range(8):
		var button := Button.new()
		var ingredient_id := ""
		if player != null:
			ingredient_id = player.hotbar_slots[index]
		var slot_name := "空" if ingredient_id == "" else RecipeDatabase.get_ingredient_name(ingredient_id)
		button.text = "%d\n%s" % [index + 1, slot_name]
		button.custom_minimum_size = Vector2(82.0, 54.0)
		button.pressed.connect(_assign_cabinet_slot.bind(index))
		cabinet_slot_box.add_child(button)


func _select_cabinet_ingredient(ingredient_id: String) -> void:
	selected_cabinet_ingredient = ingredient_id
	_refresh_cabinet_buttons()


func _assign_cabinet_slot(index: int) -> void:
	if selected_cabinet_ingredient == "":
		return
	var player := get_tree().get_first_node_in_group("player")
	if player == null:
		return
	player.set_hotbar_slot(index, selected_cabinet_ingredient)
	_refresh_cabinet_buttons()

extends CanvasLayer

const ORDER_CARD_SCENE := preload("res://scenes/ui/OrderCard.tscn")

@onready var day_label: Label = $TopBar/DayPanel/Margin/DayLabel
@onready var money_label: Label = $TopBar/MoneyPanel/Margin/MoneyLabel
@onready var reputation_label: Label = $TopBar/ReputationPanel/Margin/ReputationLabel
@onready var orders_box: HBoxContainer = $TopBar/OrdersPanel/Margin/OrdersBox
@onready var level_label: Label = $BottomBar/LevelPanel/Margin/LevelLabel
@onready var held_label: Label = $BottomBar/HeldPanel/Margin/HeldLabel


func _ready() -> void:
	add_to_group("hud")
	OrderManager.orders_changed.connect(_refresh_orders)
	GameState.money_changed.connect(_refresh_state)
	GameState.reputation_changed.connect(_refresh_state)
	refresh_all()


func refresh_all() -> void:
	_refresh_state()
	_refresh_orders()


func _refresh_state() -> void:
	day_label.text = "第 %d 日\n%s" % [GameState.day, GameState.time_text]
	money_label.text = "金钱：$%d" % GameState.money
	reputation_label.text = "声誉等级：%d  EXP %d" % [GameState.reputation_level, GameState.reputation_exp]
	level_label.text = "Lv.%d" % GameState.reputation_level
	var player := get_tree().get_first_node_in_group("player")
	held_label.text = "当前手持：%s" % (player.get_held_text() if player != null else "无")


func _refresh_orders() -> void:
	for child in orders_box.get_children():
		child.queue_free()
	for order in OrderManager.get_active_orders():
		var card := ORDER_CARD_SCENE.instantiate()
		orders_box.add_child(card)
		card.set_order(order)

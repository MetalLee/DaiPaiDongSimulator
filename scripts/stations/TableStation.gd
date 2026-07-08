extends Station

@export var table_id: int = 1

@onready var order_label: Label = $OrderLabel


func _ready() -> void:
	station_id = "table_%d" % table_id
	display_name = "%d 号桌" % table_id
	OrderManager.orders_changed.connect(_refresh)
	_refresh()


func interact(player) -> void:
	if player.held_dish == null:
		player.set_status("需要端菜上桌")
		return
	var order := OrderManager.get_order_for_table(table_id)
	if order.is_empty():
		player.set_status("这桌暂无订单")
		return
	if player.held_dish["recipe_id"] != order["recipe_id"]:
		player.set_status("菜品不符合这桌需求")
		return
	OrderManager.complete_order(order["id"])
	player.set_status("上菜成功 +$%d" % int(order["reward"]))
	player.held_dish = null
	player.refresh_hud()
	_refresh()


func get_prompt() -> String:
	return "E 上菜 %d号桌" % table_id


func _refresh() -> void:
	if order_label == null:
		return
	var order := OrderManager.get_order_for_table(table_id)
	if order.is_empty():
		order_label.text = "等待客人"
	else:
		order_label.text = "%s\n%s" % [order["recipe_name"], order["state"]]

extends Node

signal orders_changed
signal order_completed(order)
signal order_failed(order)

const TABLE_IDS := [1, 2, 3]
const RESPAWN_DELAY := 3.0

var orders: Array = []
var next_order_number: int = 1


func _ready() -> void:
	await get_tree().process_frame
	start_service()


func _process(delta: float) -> void:
	var changed := false
	for order in orders:
		if order["state"] == "waiting" or order["state"] == "cooking" or order["state"] == "ready":
			order["patience"] = maxf(0.0, order["patience"] - delta)
			changed = true
			if order["patience"] <= 0.0:
				_fail_order(order)
	if changed:
		orders_changed.emit()


func start_service() -> void:
	orders.clear()
	next_order_number = 1
	for table_id in TABLE_IDS:
		spawn_order_for_table(table_id)
	orders_changed.emit()


func spawn_order_for_table(table_id: int) -> Dictionary:
	if RecipeDatabase.recipes.is_empty():
		RecipeDatabase.load_data()
	var recipe: Dictionary = RecipeDatabase.recipes.pick_random()
	var max_patience := 60.0
	var order := {
		"id": "order_%d" % next_order_number,
		"table_id": table_id,
		"recipe_id": recipe["id"],
		"recipe_name": recipe["name"],
		"station": recipe["station"],
		"patience": max_patience,
		"max_patience": max_patience,
		"state": "waiting",
		"reward": int(recipe["base_price"])
	}
	next_order_number += 1
	orders.append(order)
	orders_changed.emit()
	return order


func get_active_orders() -> Array:
	return orders.filter(func(order): return order["state"] != "served" and order["state"] != "failed")


func get_order_for_table(table_id: int) -> Dictionary:
	for order in orders:
		if order["table_id"] == table_id and order["state"] != "served" and order["state"] != "failed":
			return order
	return {}


func find_waiting_order_for_station(station_id: String) -> Dictionary:
	for order in orders:
		if order["station"] == station_id and order["state"] == "waiting":
			return order
	return {}


func mark_cooking(order_id: String) -> void:
	var order := get_order(order_id)
	if not order.is_empty():
		order["state"] = "cooking"
		orders_changed.emit()


func mark_ready(order_id: String) -> void:
	var order := get_order(order_id)
	if not order.is_empty():
		order["state"] = "ready"
		orders_changed.emit()


func complete_order(order_id: String) -> void:
	var order := get_order(order_id)
	if order.is_empty() or order["state"] == "served" or order["state"] == "failed":
		return
	order["state"] = "served"
	var patience_ratio: float = float(order["patience"]) / float(order["max_patience"])
	var bonus := int(round(10.0 * patience_ratio))
	GameState.add_money(int(order["reward"]))
	GameState.add_reputation(10 + bonus)
	order_completed.emit(order)
	orders_changed.emit()
	_schedule_replacement(order["table_id"])


func get_order(order_id: String) -> Dictionary:
	for order in orders:
		if order["id"] == order_id:
			return order
	return {}


func _fail_order(order: Dictionary) -> void:
	order["state"] = "failed"
	order_failed.emit(order)
	orders_changed.emit()
	_schedule_replacement(order["table_id"])


func _schedule_replacement(table_id: int) -> void:
	get_tree().create_timer(RESPAWN_DELAY).timeout.connect(
		func():
			orders = orders.filter(func(existing): return existing["table_id"] != table_id or (existing["state"] != "served" and existing["state"] != "failed"))
			if get_order_for_table(table_id).is_empty():
				spawn_order_for_table(table_id)
	)

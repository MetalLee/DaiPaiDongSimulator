extends PanelContainer

@onready var table_label: Label = $Margin/Rows/TableLabel
@onready var dish_label: Label = $Margin/Rows/DishLabel
@onready var time_label: Label = $Margin/Rows/TimeLabel
@onready var state_label: Label = $Margin/Rows/StateLabel


func set_order(order: Dictionary) -> void:
	table_label.text = "%d 号桌" % int(order["table_id"])
	dish_label.text = order["recipe_name"]
	time_label.text = "剩余 %.0fs" % float(order["patience"])
	state_label.text = _state_text(order["state"])


func _state_text(state: String) -> String:
	match state:
		"waiting":
			return "等待制作"
		"cooking":
			return "烹饪中"
		"ready":
			return "待取餐"
		"served":
			return "已上菜"
		"failed":
			return "超时"
		_:
			return state

extends Node2D

@export var table_id: int = 1

@onready var label: Label = $Label


func _ready() -> void:
	label.text = "客人 %d" % table_id

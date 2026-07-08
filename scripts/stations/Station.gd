extends Node2D
class_name Station

@export var station_id: String = ""
@export var display_name: String = ""
@export var interaction_radius: float = 48.0


func can_interact(player) -> bool:
	return global_position.distance_to(player.global_position) <= interaction_radius


func interact(_player) -> void:
	pass


func get_prompt() -> String:
	return "E %s" % display_name

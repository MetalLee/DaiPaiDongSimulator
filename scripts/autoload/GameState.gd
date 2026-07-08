extends Node

signal money_changed
signal reputation_changed

var day: int = 1
var time_text: String = "19:00"
var money: int = 0
var reputation_level: int = 1
var reputation_exp: int = 0


func add_money(amount: int) -> void:
	money += amount
	money_changed.emit()


func add_reputation(amount: int) -> void:
	reputation_exp += amount
	while reputation_exp >= reputation_level * 100:
		reputation_exp -= reputation_level * 100
		reputation_level += 1
	reputation_changed.emit()


func reset_run() -> void:
	day = 1
	time_text = "19:00"
	money = 0
	reputation_level = 1
	reputation_exp = 0
	money_changed.emit()
	reputation_changed.emit()

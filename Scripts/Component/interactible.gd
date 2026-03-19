class_name InteractibleComponent
extends Node

signal interacted()

func interact_with():
	interacted.emit()


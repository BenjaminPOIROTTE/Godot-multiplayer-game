extends Node3D



func _on_interactible_component_interacted() -> void:
	print_debug("PRESSED CONNARD")
	%Tableau._randomize_word()

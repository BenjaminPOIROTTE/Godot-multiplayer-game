extends StaticBody3D



# Called when the node enters the scene tree for the first time.
func _ready() -> void:
	pass # Replace with function body.



func _randomize_word():
	var words=["Banana","kiwi","Ananas","Speculos","Flower"]
	
	%Question.text = words.pick_random()

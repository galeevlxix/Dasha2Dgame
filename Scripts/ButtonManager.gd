class_name ButtonManager
extends Node2D

var textureContainer : TextureRect

func _ready() -> void:
    print("init")
    textureContainer = get_parent().get_node("TextureContainer")
    clear()

func clear() -> void:
    var children = textureContainer.get_children() 
    for child in children:
        if child is AnimatedButton:
            child.queue_free()
    print("buttons cleared")

func add_anim_button(position : Vector2, text : String) -> Button:
    var button = AnimatedButton.new()
    if button == null:
        return null
    button.position = position
    button.text = text

    button.duration = 0.15
    button.animate_position = true
    button.animate_scale = true
    button.scale_intensity = 2.0
    button.position_value = Vector2(4.0, -4.0)    

    textureContainer.add_child(button)
    return button
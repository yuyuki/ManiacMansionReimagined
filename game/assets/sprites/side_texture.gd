extends Node2D

# Shared by Polygon2D and Sprite2D when the actor is reflected.
@export var left_facing: Texture2D
@export var right_blink: Texture2D
@export var left_blink: Texture2D
@export var blinking := false:
    set(value):
        blinking = value
        if right_facing != null:
            update_side()
var right_facing: Texture2D

func _ready() -> void:
    right_facing = get("texture")
    set_notify_transform(true)
    update_side()

func _notification(what: int) -> void:
    if what == NOTIFICATION_TRANSFORM_CHANGED and right_facing != null:
        update_side()

func update_side() -> void:
    var mirrored := global_transform.determinant() < 0
    var desired := left_facing if mirrored else right_facing
    if blinking and right_blink and left_blink:
        desired = left_blink if mirrored else right_blink
    if get("texture") != desired:
        set("texture", desired)

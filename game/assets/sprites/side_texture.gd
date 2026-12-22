extends Node2D

# Shared by Polygon2D and Sprite2D when the actor is reflected.
@export var left_facing: Texture2D
var right_facing: Texture2D

func _ready() -> void:
    right_facing = get("texture")
    set_notify_transform(true)
    update_side()

func _notification(what: int) -> void:
    if what == NOTIFICATION_TRANSFORM_CHANGED and right_facing != null:
        update_side()

func update_side() -> void:
    var desired := left_facing if global_transform.determinant() < 0 else right_facing
    if get("texture") != desired:
        set("texture", desired)

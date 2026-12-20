extends Polygon2D

# The outer thigh changes when the entire actor is reflected.
@export var left_facing: Texture2D
var right_facing: Texture2D

func _ready() -> void:
    right_facing = texture
    set_notify_transform(true)
    update_side()

func _notification(what: int) -> void:
    if what == NOTIFICATION_TRANSFORM_CHANGED and right_facing != null:
        update_side()

func update_side() -> void:
    var desired := left_facing if global_transform.determinant() < 0 else right_facing
    if texture != desired:
        texture = desired

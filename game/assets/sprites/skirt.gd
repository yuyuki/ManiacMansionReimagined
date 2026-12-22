extends Polygon2D

# Keep the bodice rigid. Spread the lower fabric over the two knees,
# regardless of which leg leads, including during animation blends.
@onready var right: Bone2D = $"../../ThighR/ShinR"
@onready var left: Bone2D = $"../../ThighL/ShinL"
@onready var player: AnimationPlayer = $"../../../../AnimationPlayer"
var rest_points := PackedVector2Array()

func _ready() -> void:
    var origin := polygon[0]
    var coords := PackedVector2Array()
    var strips: Array[PackedInt32Array] = []
    for fraction in [0.0, 0.41, 0.54, 0.64, 0.76, 0.88, 1.0]:
        var i := coords.size()
        for u in [0.0, 1.0]:
            var point := Vector2(u, fraction) * texture.get_size()
            coords.append(point)
            rest_points.append(origin + point)
        if i > 0:
            strips.append(PackedInt32Array([i-2, i-1, i+1, i]))
    uv = coords
    polygon = rest_points
    polygons = strips
    player.mixer_applied.connect(fit_skirt)
    fit_skirt()

func fit_skirt() -> void:
    var a := to_local(right.global_position)
    var b := to_local(left.global_position)
    var spread := absf(a.x - b.x)
    var points := rest_points.duplicate()
    for i in range(4, points.size()):
        var t := (uv[i].y / texture.get_height() - 0.41) / 0.59
        var side := -1.0 if i % 2 == 0 else 1.0
        points[i].x += t * (0.5 * (a.x + b.x) + side * maxf(0, spread - 20) * 0.65)
        points[i].y -= t * t * spread * 0.12
    polygon = points

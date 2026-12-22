extends Polygon2D

# Keep the bodice rigid. Spread the lower fabric over the two knees,
# regardless of which leg leads, including during animation blends.
@onready var right: Bone2D = $"../../ThighR/ShinR"
@onready var left: Bone2D = $"../../ThighL/ShinL"
@onready var player: AnimationPlayer = $"../../../../AnimationPlayer"
@onready var hip: Bone2D = $"../.."
@onready var right_foot: Bone2D = $"../../ThighR/ShinR/FootR"
@onready var left_foot: Bone2D = $"../../ThighL/ShinL/FootL"
@export var left_facing: Texture2D
@export var long_coat := false
@export var long_dress := false
var right_facing: Texture2D
var rest_points := PackedVector2Array()

func _ready() -> void:
    var origin := polygon[0]
    var coords := PackedVector2Array()
    var strips: Array[PackedInt32Array] = []
    # Keep a separate strip along the fastening so the buttons don't widen.
    var columns := [0.0, 0.18, 0.44, 0.68, 1.0] if long_coat else [0.0, 1.0]
    var rows := [0.0, 0.41, 0.49, 0.58, 0.67, 0.76, 0.84, 0.92, 1.0] if long_coat else [0.0, 0.41, 0.54, 0.64, 0.76, 0.88, 1.0]
    if long_dress:
        columns = [0.0, 0.25, 0.5, 0.75, 1.0]
        rows = [0.0, 0.41, 0.49, 0.58, 0.67, 0.76, 0.84, 0.92, 1.0]
    for fraction in rows:
        var start := coords.size()
        for u in columns:
            var i := coords.size()
            var point := Vector2(u, fraction) * texture.get_size()
            coords.append(point)
            rest_points.append(origin + point)
            if start > 0 and i > start:
                var previous := i - columns.size()
                strips.append(PackedInt32Array([previous-1, previous, i, i-1]))
    uv = coords
    polygon = rest_points
    polygons = strips
    if left_facing != null:
        right_facing = texture
        set_notify_transform(true)
        update_side()
    player.mixer_applied.connect(fit_skirt)
    fit_skirt()

func _notification(what: int) -> void:
    if what == NOTIFICATION_TRANSFORM_CHANGED and right_facing != null:
        update_side()

func update_side() -> void:
    var desired := left_facing if global_transform.determinant() < 0 else right_facing
    if texture != desired:
        texture = desired

func fit_skirt() -> void:
    var a := to_local(right.global_position)
    var b := to_local(left.global_position)
    if long_coat:
        fit_coat(a, b)
        return
    if long_dress:
        fit_dress(a, b)
        return
    var spread := absf(a.x - b.x)
    var points := rest_points.duplicate()
    for i in range(4, points.size()):
        var t := (uv[i].y / texture.get_height() - 0.41) / 0.59
        var side := -1.0 if i % 2 == 0 else 1.0
        points[i].x += t * (0.5 * (a.x + b.x) + side * maxf(0, spread - 20) * 0.65)
        points[i].y -= t * t * spread * 0.12
    polygon = points

# Find the leg centre at textile height in chest space. This follows the
# thigh above the knee and the shin below it, including a lifted heel.
func leg_x_at_height(y: float, pelvis: Vector2, knee: Vector2, ankle: Vector2) -> float:
    var start := pelvis if y <= knee.y else knee
    var finish := knee if y <= knee.y else ankle
    var fraction := clampf((y - start.y) / maxf(1.0, finish.y - start.y), 0.0, 1.0)
    return lerpf(start.x, finish.x, fraction)

# The dress already covers part of each stride. Ease the cloth over the
# leading knee and out towards the trailing shin without tracing the joint.
func fit_dress(a: Vector2, b: Vector2) -> void:
    var pelvis := to_local(hip.global_position)
    var hem_y := rest_points[-1].y - 42.0
    var ankle_r := to_local(right_foot.global_position)
    var ankle_l := to_local(left_foot.global_position)
    var r := leg_x_at_height(hem_y, pelvis, a, ankle_r)
    var l := leg_x_at_height(hem_y, pelvis, b, ankle_l)
    var knees := Vector2(-minf(a.x, b.x), maxf(a.x, b.x))
    var shins := Vector2(-minf(r, l), maxf(r, l))
    var knee := (knees - Vector2(70, 48)).max(Vector2.ZERO)
    var hem := (shins - Vector2(43, 68)).max(knee * 0.78)
    # Leave space for the shoe as the heel rises behind the body.
    var heel := maxf(0.0, rest_points[-1].y + 61.0 - minf(ankle_r.y, ankle_l.y))
    var rear_lift := 0.55 * heel * smoothstep(0.0, 110.0, shins.x)
    var points := rest_points.duplicate()
    var size := texture.get_size()
    for i in points.size():
        var t := (uv[i].y / size.y - 0.41) / 0.59
        if t <= 0.0:
            continue
        var u := uv[i].x / size.x
        var spread := knee * smoothstep(0.0, 0.5, t)
        spread += (hem - knee) * smoothstep(0.24, 1.12, t)
        points[i].x += lerpf(-spread.x, spread.y, u)
        var lift := lerpf(hem.x, hem.y, u) * (0.08 + 0.24 * absf(2.0 * u - 1.0))
        points[i].y -= t * t * (lift + rear_lift * (1.0 - u))
    polygon = points

func coat_spread(y: float, pelvis: Vector2, knee_r: Vector2, knee_l: Vector2, ankle_r: Vector2, ankle_l: Vector2) -> Vector2:
    var r := leg_x_at_height(y, pelvis, knee_r, ankle_r)
    var l := leg_x_at_height(y, pelvis, knee_l, ankle_l)
    # The painted coat is wider than a leg. Retain the original contour
    # until a leg moves beyond its allowance, then let that edge follow it.
    var rear_r := coat_calf_x(y, r, knee_r, ankle_r)
    var rear_l := coat_calf_x(y, l, knee_l, ankle_l)
    return Vector2(maxf(0.0, -minf(rear_r, rear_l) - 12.0), maxf(0.0, maxf(r, l) - 12.0))

# The back of a raised calf reaches the cloth before the shin centre does.
# Offset the sample by the vertical projection of the trouser half-width.
func coat_calf_x(y: float, centre: float, knee: Vector2, ankle: Vector2) -> float:
    var slope := maxf(0.0, (knee - ankle).normalized().x)
    var offset := 52.0 * slope
    var fraction := clampf((y + offset - knee.y) / maxf(1.0, ankle.y - knee.y), 0.0, 1.0)
    return minf(centre, lerpf(knee.x, ankle.x, fraction))

func fit_coat(a: Vector2, b: Vector2) -> void:
    var pelvis := to_local(hip.global_position)
    var ankle_r := to_local(right_foot.global_position)
    var ankle_l := to_local(left_foot.global_position)
    var points := rest_points.duplicate()
    var size := texture.get_size()
    for i in points.size():
        var t := (uv[i].y / size.y - 0.41) / 0.59
        if t <= 0.0:
            continue
        var u := uv[i].x / size.x
        var influence := smoothstep(0.0, 0.25, t)
        var y := rest_points[i].y
        var spread := coat_spread(y, pelvis, a, b, ankle_r, ankle_l)
        # Lift the stretched hem slightly and sample the legs again at its
        # actual height, so a bent shin cannot protrude through the fabric.
        var lift := 0.18 * t * influence * lerpf(spread.x, spread.y, u)
        var shifted := coat_spread(y - lift, pelvis, a, b, ankle_r, ankle_l)
        points[i].x += influence * lerpf(-shifted.x, shifted.y, smoothstep(0.18, 0.68, u))
        points[i].y -= lift
    polygon = points

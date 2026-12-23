extends Polygon2D

# The centre seam follows the gap between the legs below the shorts,
# coat or skirt. Above it the two sides share the same centre displacement.
@export var leg_split := Vector2.ZERO
@export var stride := 0.0
@export var facing := 1.0
@export var phase := 0.0:
	set(value):
		phase = value
		if is_node_ready():
			_pose()

const COLUMNS := [0.0, 0.48, 0.67, 0.82, 1.0]
var _rest := PackedVector2Array()
var _points := PackedVector2Array()
var _height := 0.0

func _ready() -> void:
	_height = texture.get_height()
	var rows := [0.0, 0.31, 0.39, 0.47, 0.54, 0.59, 0.63, 0.67, 0.71, 0.75, 0.8, 0.84, 0.88, 0.92, 0.96, 1.0]
	rows.append(leg_split.y / _height)
	rows.sort()
	var strips: Array[PackedInt32Array] = []
	for side in [-1, 1]:
		var outer := 0.0 if side < 0 else float(texture.get_width())
		for row in rows.size():
			for column in COLUMNS.size():
				var i := _rest.size()
				_rest.append(Vector2(lerpf(leg_split.x, outer, COLUMNS[column]), rows[row] * _height))
				if row > 0 and column > 0:
					var above := i - COLUMNS.size()
					strips.append(PackedInt32Array([above - 1, above, i, i - 1]))
	uv = _rest
	polygons = strips
	_points.resize(_rest.size())
	_pose()

func _pose() -> void:
	var sway := sin(TAU * phase) * _height * 0.006
	var torso := Vector2(sway, sin(2.0 * TAU * (phase + 0.025)) * _height * 0.0065)
	var half := _rest.size() >> 1
	for side in [-1, 1]:
		var first := 0 if side < 0 else half
		var t := fposmod(phase + (0.5 if side > 0 else 0.0), 1.0)
		var swing := maxf(0.0, t * 2.0 - 1.0)
		var lift := sin(PI * swing)
		var reach := 0.25 - t if t <= 0.5 else -0.25 + 0.5 * smoothstep(0.0, 1.0, swing)
		var lead := cos(TAU * t)
		var foot := Vector2(0, stride * (facing * reach - 0.16 * lift))
		var hand := Vector2(side * (5.0 + 4.0 * lead), -facing * lead * _height * 0.019)
		for i in range(first, first + half):
			var source := _rest[i]
			var y := source.y / _height
			var arm := smoothstep(0.48, 0.82, COLUMNS[i % COLUMNS.size()])
			arm *= smoothstep(0.39, 0.62, y) * (1.0 - smoothstep(0.65, 0.72, y))
			var ankle := smoothstep(leg_split.y, _height * 0.935, source.y)
			var knee := Vector2(side * 5.0 * lift, stride * (0.035 * facing * lead - 0.08 * lift))
			_points[i] = source + (torso + hand * arm).lerp(foot, ankle) + knee * sin(PI * ankle)
	polygon = _points

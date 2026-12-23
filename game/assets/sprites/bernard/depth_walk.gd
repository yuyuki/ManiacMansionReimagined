extends Polygon2D

# The rows follow the shirt, elbow, belt, crotch, knee, cuff and sole of
# Bernard's two 364 x 1458 cutouts. Split the strips only inside transparent
# gaps so that each hand and foot can move independently of the trunk.
const ROWS := [0, 410, 475, 610, 645, 700, 755, 810, 895, 1010, 1126, 1250, 1340, 1458]
const SEAMS := [102, 102, 102, 102, 99, 95, 85, 81, 76, 76]
const CENTER := 182.0
const HAND_END := 9

@export var stride := 0.0
@export var facing := 1.0
@export var phase := 0.0:
	set(value):
		phase = value
		if is_node_ready():
			_pose()

var _rest := PackedVector2Array()
var _strips: Array[PackedInt32Array] = []

func _ready() -> void:
	for side in [-1, 1]:
		for arm in [false, true]:
			for row in range(HAND_END + 1 if arm else ROWS.size()):
				var seam := float(SEAMS[row]) if row <= HAND_END else 0.0
				var inner := seam if arm else CENTER
				var outer := 0.0 if arm else seam
				var i := _rest.size()
				for x in [inner, outer]:
					_rest.append(Vector2(CENTER + side * (CENTER - x), ROWS[row]))
				if row > 0:
					_strips.append(PackedInt32Array([i - 2, i - 1, i + 1, i]))
	uv = _rest
	polygons = _strips
	_pose()

func _pose() -> void:
	var points := _rest.duplicate()
	var i := 0
	for side in [-1, 1]:
		var t := fposmod(phase + (0.5 if side > 0 else 0.0), 1.0)
		# Stance covers half a cycle. Its velocity exactly cancels the room
		# translation. In swing the knee leads the foot to the next contact.
		var swing := maxf(0.0, 2.0 * t - 1.0)
		var reach := 0.25 - t if t <= 0.5 else -0.25 + 0.5 * smoothstep(0.0, 1.0, swing)
		var lift := sin(PI * swing)
		var foot := facing * stride * reach - 54.0 * lift
		var lead := cos(TAU * t)
		var bob := 10.0 * sin(TAU * 2.0 * (phase + 0.025))
		var sway := 9.0 * sin(TAU * phase)
		for arm in [false, true]:
			for row in range(HAND_END + 1 if arm else ROWS.size()):
				var y := float(ROWS[row])
				var delta := Vector2(sway, bob)
				if arm:
					var weight := smoothstep(610.0, 905.0, y)
					delta += Vector2(side * (6.0 + 5.0 * lead), -facing * lead * 31.0 - 8.0 * lead * lead) * weight
				elif y > 895.0:
					var ankle := smoothstep(895.0, 1340.0, y)
					var knee := sin(PI * ankle)
					delta = delta.lerp(Vector2(0.0, foot), ankle)
					delta += Vector2(side * 7.0 * lift, -lift * 28.0 + facing * 10.0 * lead) * knee
				for edge in 2:
					points[i] += delta
					i += 1
	polygon = points

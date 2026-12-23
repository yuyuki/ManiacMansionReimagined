extends SceneTree

# Independent expected times in seconds. Zero means no visible eyes on the model.
const BLINKS := {
	"bernard": 1.5, "dave": 1.32, "jeff": 1.73, "michael": 1.47, "razor": 1.18,
	"wendy": 1.64, "sandy": 1.41, "dr_fred": 1.58, "syd": 0.0, "nurse_edna": 0.0,
	"weird_ed": 0.0, "green_tentacle": 0.0, "purple_tentacle": 0.0
}
const HEAD := "Skeleton/Hip/Chest/Head/Art"
var failures := 0

func _initialize() -> void:
	call_deferred("run")

func check(condition: bool, message: String) -> void:
	if not condition:
		failures += 1
		push_error(message)

func inspect_view(id: String, actor: Node2D, direction: String) -> void:
	var label := id + " " + direction
	if actor == null:
		check(false, label + " missing actor")
		return
	var player := actor.get_node_or_null("AnimationPlayer") as AnimationPlayer
	if player == null:
		check(false, label + " missing AnimationPlayer")
		return
	var side := direction == "Left" or direction == "Right"
	var profile := side and not id.ends_with("_tentacle")
	var clip := "idle" if side else "idle_" + direction.to_lower()
	if not player.has_animation(clip) or (profile and not player.has_animation("walk")):
		check(false, label + " missing animation")
		return
	check(player.current_animation == clip and player.is_playing(), label + " starts the expected idle")
	var length := player.current_animation_length
	check(player.get_animation(clip).loop_mode == Animation.LOOP_LINEAR, label + " loops")
	var sprite := actor.get_node_or_null(HEAD if profile else ("Right" if side else direction)) as Sprite2D
	if sprite == null or sprite.texture == null:
		check(false, label + " missing sprite or texture")
		return
	var reversed_head := direction == "Left" and id in ["syd", "razor", "wendy"]
	var part := "head_reverse" if reversed_head else "head"
	var opened := part if profile else ("right_idle" if side else direction.to_lower() + "_idle")
	var start: float = BLINKS[id]
	var blinks := start > 0.0 and direction != "Back"
	var time := start if blinks else length / 2.0
	var origin := actor.transform
	player.seek(time - 0.01, true)
	check(sprite.is_visible_in_tree() and sprite.texture != null and sprite.texture.resource_path.ends_with("/" + opened + ".png"),
		label + " open or unchanging texture")
	player.advance(0.02)
	var closed := part + "_blink" if profile else "front_blink"
	var expected := closed if blinks else opened
	if sprite.texture == null:
		check(false, label + " missing texture during blink")
		return
	check(sprite.texture.resource_path.ends_with("/" + expected + ".png"), label + " applicable blink")
	check(is_equal_approx(player.current_animation_position, time + 0.01), label + " phase preserved")
	if not profile:
		var material := sprite.material as ShaderMaterial
		if material == null or material.shader == null:
			check(false, label + " missing breathing material or shader")
			return
		var breath: Variant = material.get_shader_parameter("breath_pixels")
		var fixed: Variant = material.get_shader_parameter("fixed_row")
		if not (breath is float and fixed is float):
			check(false, label + " missing breathing parameters")
			return
		check(breath > 0.0, label + " breath")
		check(fixed > 0.0 and fixed < 0.9, label + " base is outside breathing region")
		check(absf(sprite.position.y + sprite.texture.get_height() * sprite.scale.y) <= 3.0,
			label + " grounded sprite")
	player.advance(0.15)
	check(sprite.texture != null and sprite.texture.resource_path.ends_with("/" + opened + ".png"), label + " eyes reopen")
	player.seek(length - 0.01, true)
	player.advance(0.02)
	check(player.current_animation_position < 0.1 and actor.transform == origin, label + " loop without drift")
	if profile:
		player.seek(time + 0.01, true)
		player.play("walk", 0.0)
		player.advance(0.0)
		check(sprite.texture != null and sprite.texture.resource_path.ends_with("/" + opened + ".png"), label + " interruption opens eyes")

func run() -> void:
	for id in BLINKS:
		var packed := load("res://assets/sprites/%s/idle_demo.tscn" % id) as PackedScene
		check(packed != null, "%s idle demo" % id)
		if not packed:
			continue
		var demo := packed.instantiate() as Node2D
		if demo == null:
			check(false, "%s missing demo root" % id)
			continue
		root.add_child(demo)
		await process_frame
		var left := demo.get_node_or_null("Left/AnimationPlayer") as AnimationPlayer
		if left == null:
			check(false, "%s missing Left/AnimationPlayer" % id)
			demo.free()
			continue
		var phase := left.current_animation_position
		for direction in ["Front", "Back", "Right", "Left"]:
			if direction == "Left":
				check(left.current_animation_position == phase, "%s independent instances" % id)
			inspect_view(id, demo.get_node_or_null(direction) as Node2D, direction)
		demo.free()
	print("IdleCast: ", "OK" if failures == 0 else "FAILED")
	quit(0 if failures == 0 else 1)

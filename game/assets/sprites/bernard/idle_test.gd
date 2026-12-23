extends SceneTree

const RIG = preload("res://assets/sprites/bernard/bernard.tscn")
const HEAD = "Skeleton/Hip/Chest/Head/Art"
var failures := 0

func _initialize() -> void:
	call_deferred("run")

func check(condition: bool, message: String) -> void:
	if condition:
		print("OK: ", message)
	else:
		failures += 1
		push_error(message)

func play_at(actor: Node2D, clip: StringName, phase: float) -> void:
	var player: AnimationPlayer = actor.get_node("AnimationPlayer")
	player.play(clip, 0.0)
	player.advance(0.0)
	player.seek(phase, true)

func texture_is(sprite: Sprite2D, name: String) -> bool:
	return sprite.texture.resource_path.ends_with("/" + name + ".png")

func run() -> void:
	var a: Node2D = RIG.instantiate()
	var b: Node2D = RIG.instantiate()
	root.add_child(a)
	root.add_child(b)
	var player: AnimationPlayer = a.get_node("AnimationPlayer")
	var front: Sprite2D = a.get_node("Front")
	var back: Sprite2D = a.get_node("Back")
	var side: Sprite2D = a.get_node(HEAD)
	var other_front: Sprite2D = b.get_node("Front")
	var skeleton: Node2D = a.get_node("Skeleton")
	var other_material := other_front.material as ShaderMaterial
	var back_material := back.material as ShaderMaterial
	var ground := Vector2(182, 1454)
	check((front.position + ground * front.scale).is_zero_approx(), "front ground anchor")
	check((back.position + ground * back.scale).is_zero_approx(), "back ground anchor")

	play_at(b, &"idle_front", 0.5)
	var other_breath: float = other_material.get_shader_parameter("breath_pixels")
	play_at(a, &"idle_front", 1.49)
	check(front.visible and not back.visible and not skeleton.visible, "front only")
	check(texture_is(front, "front_idle"), "front eyes open before blink")
	player.advance(0.02)
	check(texture_is(front, "front_blink"), "front blink at 1.51 s")
	check(player.current_animation_position > 1.5, "breathing phase continues through blink")
	check(texture_is(other_front, "front_idle") and is_equal_approx(other_breath,
		other_material.get_shader_parameter("breath_pixels")), "second instance independent")
	player.advance(0.15)
	check(texture_is(front, "front_idle"), "front eyes reopen")
	player.seek(2.99, true)
	player.advance(0.02)
	check(player.current_animation_position < 0.1 and texture_is(front, "front_idle"), "front loop closes cleanly")

	play_at(a, &"idle_back", 1.51)
	check(back.visible and not front.visible and not skeleton.visible, "back only")
	check(texture_is(back, "back_idle"), "back has no blink texture")
	check(float(back_material.get_shader_parameter("breath_pixels")) > 0.0, "back breathing")

	play_at(a, &"idle", 1.51)
	check(skeleton.visible and not front.visible and not back.visible, "side only")
	check(texture_is(side, "head_blink"), "side blink")
	a.scale.x = -1.0
	check(texture_is(side, "head_blink") and player.current_animation_position > 1.5, "mirror preserves blink phase")
	play_at(a, &"walk", 0.175)
	check(texture_is(side, "head"), "walk interrupts closed eyes")
	play_at(a, &"idle", 0.0)
	check(texture_is(side, "head"), "return to open eyes")

	a.queue_free()
	b.queue_free()
	print("OrientationIdle: ", "OK" if failures == 0 else "FAILED")
	quit(0 if failures == 0 else 1)

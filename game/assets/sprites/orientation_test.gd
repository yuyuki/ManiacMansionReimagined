extends SceneTree

const CAST := ["bernard", "dave", "jeff", "michael", "razor", "syd", "wendy", "sandy",
	"dr_fred", "nurse_edna", "weird_ed", "green_tentacle", "purple_tentacle"]
const DIRECTIONS := ["Front", "Right", "Back", "Left"]
const FLOOR := 750.0
var failures := 0

func _initialize() -> void:
	call_deferred("run")

func check(condition: bool, message: String) -> void:
	if condition:
		print("OK: ", message)
	else:
		failures += 1
		push_error(message)

func run() -> void:
	for id in CAST:
		var path := "res://assets/sprites/%s/orientation_demo.tscn" % id
		var packed := load(path) as PackedScene
		check(packed != null, "%s demo loads" % id)
		if packed == null:
			continue
		var demo := packed.instantiate() as Node2D
		root.add_child(demo)
		await process_frame
		var tentacle: bool = id.ends_with("_tentacle")
		var heights: Array[float] = []
		var front_scale := Vector2.ZERO
		for direction in DIRECTIONS:
			var view := demo.get_node_or_null(NodePath(direction)) as Node2D
			var label: String = "%s %s" % [id, direction]
			check(view != null, label + " present")
			if view == null:
				continue
			check((view.transform.determinant() < 0.0) == (direction == "Left"),
				label + " mirror orientation")
			if tentacle or direction == "Front" or direction == "Back":
				var sprite := view as Sprite2D
				check(sprite != null and sprite.texture != null and not sprite.centered,
					label + " prepared texture")
				if sprite == null or sprite.texture == null:
					continue
				if direction == "Front":
					front_scale = sprite.scale.abs()
				check(sprite.scale.abs().is_equal_approx(front_scale), label + " scale matches front")
				var resource_direction: String = "right" if direction == "Left" else direction.to_lower()
				check(sprite.texture.resource_path.ends_with("/" + resource_direction + "_idle.png"),
					label + " expected texture")
				# The Python pipeline test measures the alpha silhouette. Here use
				# texture metadata (no GPU readback) and the four-pixel padding.
				var size := sprite.texture.get_size()
				check(size.x > 8.0 and size.y > 8.0, label + " texture size")
				var ground := sprite.transform * Vector2(0, size.y - 4.0)
				check(absf(ground.y - FLOOR) <= 2.0, label + " aligned to floor")
				heights.append((size.y - 8.0) * sprite.transform.y.length())
			else:
				# The instance may mirror the rig, but only Skeleton sets its size.
				check(view.scale.abs().is_equal_approx(Vector2.ONE), label + " unit rig scale")
				var skeleton := view.get_node_or_null("Skeleton") as Skeleton2D
				check(skeleton != null and skeleton.scale.is_equal_approx(front_scale),
					label + " skeleton scale matches front and back")
				var player := view.get_node_or_null("AnimationPlayer") as AnimationPlayer
				check(player != null and player.has_animation("idle") and not player.is_playing(),
					label + " existing rig paused at rest")
				check(is_equal_approx(view.position.y, FLOOR), label + " rig origin on floor")
		if heights.size() >= 2:
			check(float(heights.max()) - float(heights.min()) <= 2.0, id + " orientation heights agree")
		demo.free()
	print("OrientationCast: ", "OK" if failures == 0 else "FAILED")
	quit(0 if failures == 0 else 1)

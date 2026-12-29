extends RefCounted

# Independent landmarks read from room_01. The same verb can reach several props.
func landmark(feet: Vector2, verb: String) -> Vector2:
	match roundi(feet.x):
		826: return Vector2(761, 622)
		821: return Vector2(766, 619)
		751: return Vector2(806, 533)
		801: return Vector2(746, 532)
		864: return Vector2(919, 536)
		121: return Vector2(66, 630)
		143: return Vector2(88, 638)
		141:
			if verb == "open": return Vector2(88, 623)
			if verb == "close": return Vector2(94, 663)
			return Vector2(86, 633)
		167: return Vector2(122, 690) if verb == "detach" else Vector2(112, 700)
		536: return Vector2(591, 670)
		1097: return Vector2(1042, 670)
		1128: return Vector2(1073, 640 if verb == "close" else 663)
	return Vector2.INF

func check(scene, actor, verb: String, interrupt := false, vent_open := false):
	var layer = scene.get_node("Yard/YardLayer")
	var rig = actor.get_child(0)
	var hip = rig.get_node("Skeleton/Hip")
	var arm: Bone2D = hip.get_node("Chest/ArmR/ForearmR")
	var left = hip.get_node("ThighL/ShinL/FootL")
	var right = hip.get_node("ThighR/ShinR/FootR")
	var feet: Vector2 = layer.to_local(actor.global_position)
	var target = landmark(feet, verb)
	if verb == "tap":
		target = Vector2(1073, 640 if vent_open else 663)
	var anchors = [layer.to_local(left.global_position), layer.to_local(right.global_position)]
	var label = "%s %s at %s" % [actor.name, verb, feet]
	assert(target.is_finite(), label)
	assert(signf(rig.scale.x) == signf(target.x - feet.x), label)
	var nearest := INF
	var withdrew := false
	var second_hit := false
	var frame := 0
	while scene.call("HandlingProp"):
		assert(frame < 60, label)
		assert(feet.distance_to(layer.to_local(actor.global_position)) < 0.1, label)
		assert(anchors[0].distance_to(layer.to_local(left.global_position)) < 0.5, label)
		assert(anchors[1].distance_to(layer.to_local(right.global_position)) < 0.5, label)
		var tip: Vector2 = layer.to_local(arm.to_global(Vector2.DOWN * arm.get_length()))
		if frame >= 9 and frame <= 14:
			nearest = minf(nearest, tip.distance_to(target))
		if verb == "tap" and nearest < 2:
			# At 30 fps the strikes are 7.2 frames apart, with an 8 px recoil.
			if frame in range(14, 19) and tip.distance_to(target + Vector2(8, 0)) < 2:
				withdrew = true
			if withdrew and frame in range(18, 23) and tip.distance_to(target) < 2:
				second_hit = true
		if (frame in [12, 16, 23] or (verb == "tap" and frame == 19)) and "--capture" in OS.get_cmdline_user_args():
			await RenderingServer.frame_post_draw
			var path = "user://contact_%s_%s_%d_%d_%d.png" % [actor.name, verb, roundi(feet.x), roundi(target.y), frame]
			assert(scene.get_viewport().get_texture().get_image().save_png(path) == OK)
		frame += 1
		await scene.get_tree().process_frame
		if interrupt and frame == 16:
			break
	assert(nearest < 2, "%s hand error %.2f px" % [label, nearest])
	if interrupt:
		assert(scene.call("HandlingProp"), label)
		return
	if verb == "tap":
		assert(withdrew and second_hit, "%s missing recoil or second tap at %s" % [label, target])
	var player = rig.get_node("AnimationPlayer")
	assert(player.is_playing() and player.current_animation in ["idle", "speak"], label)
	print("OK gesture ", label)

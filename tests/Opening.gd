extends SceneTree

func _initialize():
	run.call_deferred()

func capture(stage):
	if "--capture" in OS.get_cmdline_user_args():
		await RenderingServer.frame_post_draw
		assert(root.get_texture().get_image().save_png("user://opening_" + stage + ".png") == OK)

func run():
	create_timer(35).timeout.connect(func(): quit(1))
	var scene = load(ProjectSettings.get_setting("application/run/main_scene")).instantiate()
	root.add_child(scene)
	await process_frame
	var menu = scene.get_node("Selection")
	var intro = scene.get_node("Intro")
	assert(intro.visible and intro.get_node("Video").is_playing())
	if "--skip" in OS.get_cmdline_user_args():
		intro.get_node("Skip").pressed.emit()
	else:
		await menu.visibility_changed
	await process_frame
	assert(menu.visible and not intro.visible)
	assert(menu.get_node("Start").disabled)
	assert(menu.get_node("Language").text == "English")
	menu.get_node("Language").pressed.emit()
	assert(menu.get_node("Language").text == "Français")
	menu.get_node("Language").pressed.emit()
	for id in ["syd", "michael", "wendy"]:
		menu.get_node(id).pressed.emit()
	assert(menu.get_node("dave").disabled)
	await capture("selection")
	menu.get_node("syd").pressed.emit()
	assert(menu.get_node("Start").disabled)
	menu.get_node("bernard").pressed.emit()
	assert(not menu.get_node("Start").disabled)
	menu.get_node("Start").pressed.emit()
	await process_frame
	var yard = scene.get_node("Yard")
	var party = yard.get_node("Party")
	assert(party.get_child_count() == 3)
	await capture("yard")
	if not await check_overlap(party):
		push_error("Party layers overlap or feet are sorted incorrectly")
		quit(1)
		return
	var click = InputEventMouseButton.new()
	click.button_index = MOUSE_BUTTON_LEFT
	click.pressed = true
	click.position = Vector2(1020, 900)
	for slot in range(3):
		var actor = party.get_child(slot)
		assert(actor.name == ["michael", "wendy", "bernard"][slot])
		var x = actor.position.x
		assert(is_equal_approx(actor.scale.x, yard.ActorScale * yard.size.y / yard.texture.get_height()))
		var player = actor.get_child(0).get_node("AnimationPlayer")
		assert(is_equal_approx(player.speed_scale, 1.0))
		scene.get_node("Slot%d" % slot).pressed.emit()
		yard.gui_input.emit(click)
		assert(is_equal_approx(player.speed_scale, yard.WalkRate))
		await create_timer(0.15).timeout
		assert(actor.position.x > x)
		if slot < 2:
			assert(is_equal_approx(party.get_child(slot + 1).position.x, 315.0 + (slot + 1) * 150))
	await capture("walk")
	var last = party.get_child(2)
	click.position = Vector2(last.position.x - 45, last.position.y)
	yard.gui_input.emit(click)
	await create_timer(0.8).timeout
	assert(last.position.is_equal_approx(click.position))
	assert(is_equal_approx(last.get_child(0).get_node("AnimationPlayer").speed_scale, 1.0))
	print("OK opening, translations, selection, party and walking")
	quit(0)

func check_overlap(party):
	var michael = party.get_node("michael")
	var wendy = party.get_node("wendy")
	var start_m = michael.position
	var start_w = wendy.position
	michael.position = Vector2(910, 969)
	wendy.position = Vector2(904, 880)
	await process_frame
	await process_frame
	await capture("michael_front")
	if michael.z_index <= wendy.z_index + 9: return false
	michael.position.y = 815
	await process_frame
	await process_frame
	await capture("wendy_front")
	if wendy.z_index <= michael.z_index + 9: return false
	michael.position = start_m
	wendy.position = start_w
	await process_frame
	await process_frame
	return wendy.z_index > michael.z_index + 9

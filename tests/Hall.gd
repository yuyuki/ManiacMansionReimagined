extends SceneTree

const FRONT = Vector2(102, 488)
const DOOR = Vector2(749, 533)
const STATUE = Vector2(669, 452)
const CELLAR = Vector2(1191, 455)

func _initialize():
	run.call_deferred()

func key(code):
	var event = InputEventKey.new()
	event.keycode = code
	event.pressed = true
	root.push_input(event)
	event.pressed = false
	root.push_input(event)

func click(room, point, right = false):
	var target = current_scene.get_node(room)
	assert(target.visible, room)
	if room == "Yard":
		point = target.get_node("YardLayer").transform * point
	var event = InputEventMouseButton.new()
	event.button_index = MOUSE_BUTTON_RIGHT if right else MOUSE_BUTTON_LEFT
	event.position = target.get_global_transform_with_canvas() * point
	event.pressed = true
	root.push_input(event, true)
	event.pressed = false
	root.push_input(event, true)

func action(room, point, verb):
	click(room, point, true)
	await process_frame
	var wheel = current_scene.get_node("Modal/Wheel")
	assert(wheel.is_visible_in_tree() and wheel.has_node(verb), room + "/" + verb)
	var sector = wheel.get_node(verb)
	assert(not sector.tooltip_text.is_empty())
	sector.pressed.emit()
	await create_timer(16).timeout

func intercept(args):
	change_scene_to_file("res://scenes/rooms/room_10.tscn")
	await scene_changed
	await process_frame
	var flee = "--flee" in args
	if not flee:
		await action("Hall", STATUE, "Push")
	key(KEY_2)
	await process_frame
	click("Fence", Vector2(1540, 860))
	await create_timer(16).timeout
	assert(current_scene.has_node("Yard/Party/razor"))
	await action("Yard", Vector2(919, 536), "Ring")
	var camera = current_scene.get_node("EdInterior")
	var deadline = create_timer(15)
	while camera.visible and deadline.time_left > 0:
		await process_frame
	assert(not camera.visible)
	if "--follow" in args:
		await action("Yard", Vector2(919, 536), "Ring")
		assert(current_scene.get_node("EdInterior").visible)
	if flee:
		key(KEY_1)
		await process_frame
		assert(current_scene.get_node("Hall").visible)
	var arrived = create_timer(45)
	while not current_scene.has_node("Hall/Party/weird_ed") and arrived.time_left > 0:
		await process_frame
	assert(current_scene.has_node("Hall/Party/weird_ed"))
	assert(current_scene.get_node("Hall").visible and not current_scene.get_node("EdInterior").visible)
	var ed = current_scene.get_node("Hall/Party/weird_ed")
	assert(ed.position.y < 240)
	if flee:
		click("Hall", FRONT)
	else:
		key(KEY_2)
		await create_timer(4).timeout
		assert(current_scene.get_node("Hall").visible and ed.position.y > 500)
		if "--capture" in args:
			await RenderingServer.frame_post_draw
			root.get_texture().get_image().save_png(OS.get_environment("TEMP") + "/ed-hall.png")
	await create_timer(12).timeout
	assert(current_scene.has_node("Yard/Party/razor") and not current_scene.has_node("Yard/Party/weird_ed"))
	assert(not current_scene.has_node("Hall/Party/weird_ed"))
	assert(current_scene.has_node("Yard/Party/dave" if flee else "Dungeon/Party/dave"))
	key(KEY_F5)
	await process_frame
	var saves = Array(DirAccess.get_files_at("user://")).filter(func(f): return f.begins_with("opening-save-"))
	assert(saves.size() == 1)
	var raw = JSON.parse_string(FileAccess.get_file_as_string("user://" + saves[0]))
	assert(raw.Hall.Holder == null and raw.Yard.Mail.Journey == null and not raw.Yard.Mail.EdAway)
	assert(raw.Players[0].Dungeon == (not flee) and raw.Players[1].Yard)
	key(KEY_2)
	await create_timer(2).timeout
	assert(current_scene.get_node("Yard").visible)
	# With the hall now empty, the next ring must reach the front door.
	await action("Yard", Vector2(919, 536), "Ring")
	await create_timer(41).timeout
	assert(current_scene.has_node("Yard/Party/weird_ed"))
	current_scene.queue_free()
	await process_frame
	OS.delay_msec(150)
	print("OK hall interception ", args)
	quit()

func run():
	if not "hall-test-" in OS.get_user_data_dir():
		push_error("Use an isolated APPDATA directory named hall-test-<id>")
		quit(1)
		return
	if "--lounge" in OS.get_cmdline_user_args():
		change_scene_to_file("res://scenes/rooms/room_10.tscn")
		await scene_changed
		await process_frame
		await action("Hall", Vector2(1461, 434), "Open")
		await action("Hall", Vector2(1461, 434), "Enter")
		assert(current_scene.get_node("Lounge/Party/dave").position.distance_to(Vector2(130, 780)) < 2)
		click("Lounge", Vector2(1470, 430), true)
		await process_frame
		assert(not current_scene.get_node("Modal/Wheel").has_node("Enter"))
		current_scene.get_node("Modal").hide()
		await action("Lounge", Vector2(65, 430), "Enter")
		assert(current_scene.get_node("Hall/Party/dave").position.distance_to(Vector2(1370, 735)) < 2)
		current_scene.queue_free()
		await process_frame
		OS.delay_msec(150)
		print("OK hall - lounge - hall")
		quit()
		return
	if "--intercept" in OS.get_cmdline_user_args():
		await intercept(OS.get_cmdline_user_args())
		return
	change_scene_to_file("res://scenes/opening.tscn")
	await scene_changed
	var menu = current_scene.get_node("Selection")
	var en = "--en" in OS.get_cmdline_user_args()
	if en:
		menu.get_node("Language").pressed.emit()
	var friend = "razor"
	for arg in OS.get_cmdline_user_args():
		if arg.begins_with("--friend="):
			friend = arg.trim_prefix("--friend=")
	for id in [friend, "bernard" if friend != "bernard" else "razor", "Start"]:
		menu.get_node(id).pressed.emit()
	current_scene.get_node("Intro/Skip").pressed.emit()
	await process_frame
	key(KEY_ESCAPE)
	await process_frame
	click("Fence", Vector2(1540, 860))
	await create_timer(16).timeout
	click("Yard", DOOR)
	await process_frame
	assert(current_scene.has_node("Yard/Party/dave"))
	click("Yard", Vector2(755, 621))
	await create_timer(16).timeout
	click("Yard", Vector2(766, 619))
	await create_timer(3).timeout
	await action("Yard", DOOR, "Unlock")
	# Reload a version 1 save without the optional hall fields.
	key(KEY_F5)
	var files = DirAccess.get_files_at("user://")
	var saves = Array(files).filter(func(file): return file.begins_with("opening-save-") and file.ends_with(".json"))
	assert(saves.size() == 1, "Use a fresh test directory")
	var path = "user://" + saves[0]
	var raw = FileAccess.get_file_as_string(path)
	assert(JSON.parse_string(raw).Yard.KeyOwner == 0)
	# Preserve integer tokens required by System.Text.Json.
	var fields = RegEx.create_from_string(',"Hall":(false|[{][^}]*[}])')
	var old_format = fields.sub(raw, "", true)
	assert(not '"Hall":' in old_format)
	var legacy = FileAccess.open(path, FileAccess.WRITE)
	legacy.store_string(old_format)
	legacy.close()
	var previous = current_scene
	key(KEY_F6)
	await create_timer(1).timeout
	assert(not is_instance_valid(previous) and current_scene.has_node("Yard/Party/dave"))
	await action("Yard", DOOR, "Enter")
	assert(current_scene.has_node("Hall/Party/dave"))
	click("Hall", Vector2(295, 350))
	assert(("time" if en else "heure") in current_scene.get_node("Speech").text)
	for point in [Vector2(942, 450), Vector2(575, 490), Vector2(1045, 490),
			Vector2(583, 580), Vector2(1048, 580), Vector2(667, 307), STATUE]:
		click("Hall", point)
		assert(current_scene.get_node("Speech").visible and current_scene.get_node("Speech").text.length() > 10)
	await action("Hall", Vector2(837, 380), "Climb")
	await action("Hall", FRONT, "Close")
	await action("Hall", FRONT, "Open")
	await action("Hall", Vector2(479, 433), "Open")
	await action("Hall", Vector2(1461, 434), "Open")
	await action("Hall", STATUE, "Push")
	assert(current_scene.get_node("Hall/Party/dave").position.distance_to(Vector2(554,696)) < 2)
	if "--capture" in OS.get_cmdline_user_args():
		await RenderingServer.frame_post_draw
		root.get_texture().get_image().save_png(OS.get_environment("TEMP") + "/hall-play.png")
	key(KEY_2)
	click("Fence", Vector2(1540, 860))
	await create_timer(16).timeout
	click("Yard", DOOR)
	await create_timer(16).timeout
	assert(current_scene.has_node("Hall/Party/" + friend))
	var old = current_scene
	key(KEY_F5)
	key(KEY_F6)
	await create_timer(1).timeout
	assert(not is_instance_valid(old))
	assert(current_scene.get_node("Fence/Party").get_child_count() == 1)
	await action("Hall", CELLAR, "Enter")
	assert(current_scene.has_node("Basement/Party/" + friend))
	assert(current_scene.get_node("Basement/Party/" + friend).position.distance_to(Vector2(1410, 650)) < 2)
	await action("Basement", Vector2(1420, 410), "Climb")
	assert(current_scene.has_node("Hall/Party/" + friend))
	assert(current_scene.get_node("Hall/Party/" + friend).position.distance_to(Vector2(1192, 699)) < 2)
	await action("Hall", Vector2(479, 433), "Close")
	await action("Hall", Vector2(1461, 434), "Close")
	key(KEY_1)
	await action("Hall", STATUE, "Release")
	await action("Hall", STATUE, "Pull")
	click("Hall", Vector2(810, 875))
	await create_timer(6).timeout
	assert(current_scene.get_node("Hall/Party/dave").position.distance_to(Vector2(810,875)) < 2)
	await action("Hall", CELLAR, "Open")
	assert(current_scene.has_node("Hall/Party/dave"))
	for i in 2:
		click("Hall", FRONT)
		await create_timer(16).timeout
		assert(current_scene.has_node("Yard/Party/dave") and current_scene.has_node("Hall/Party/" + friend))
		click("Yard", DOOR)
		await create_timer(16).timeout
		assert(current_scene.has_node("Hall/Party/dave"))
	key(KEY_2)
	await action("Hall", STATUE, "Pull")
	await action("Hall", STATUE, "Release")
	current_scene.queue_free()
	await process_frame
	OS.delay_msec(150) # Let the audio thread release the exterior stream under --fixed-fps.
	print("OK hall ", "EN" if en else "FR")
	quit()

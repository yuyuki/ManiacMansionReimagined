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

func check_hidden_library_prop(point, action_name):
	var library = current_scene.get_node("Library")
	var hover = current_scene.get_node("Target")
	var motion := InputEventMouseMotion.new()
	motion.position = library.get_global_transform_with_canvas() * point
	root.push_input(motion, true)
	await process_frame
	assert(not hover.visible, "Hidden hover at " + str(point))
	click("Library", point, true)
	await process_frame
	var wheel = current_scene.get_node("Modal/Wheel")
	assert(wheel.has_node("Inventory") and not wheel.has_node(action_name), str(point))
	assert(not wheel.has_node("Inspect") and not wheel.has_node("Repair"))
	current_scene.get_node("Modal").hide()

func check_library():
	change_scene_to_file("res://scenes/rooms/room_05.tscn")
	await scene_changed
	await process_frame
	var library = current_scene.get_node("Library")
	var wheel = current_scene.get_node("Modal/Wheel")
	var notice := Vector2(822, 544)
	var left := Vector2(255, 456)
	var right := Vector2(1387, 450)
	var phone := Vector2(1264, 515)
	var lights = library.get_node("LibraryLayer/Lighting").material
	var shade = library.get_node("LibraryLayer/Lighting")
	assert(shade.z_index > 4 * 16 + 9)
	for hud in ["Speech", "Target", "Modal"]:
		assert(current_scene.get_node(hud).z_index > shade.z_index, hud)
	assert(lights.get_shader_parameter("lamps") == Vector2.ZERO)
	assert(not lights.get_shader_parameter("torch_on"))
	for spot in [left, right]:
		await check_hidden_library_prop(spot, "TurnOn")
		click("Library", spot)
		await create_timer(3).timeout
		assert(lights.get_shader_parameter("lamps") == Vector2.ZERO)
	await check_hidden_library_prop(notice, "Read")
	await check_hidden_library_prop(phone, "Take")
	click("Library", Vector2(105, 425), true)
	await process_frame
	assert(wheel.has_node("Open") or wheel.has_node("Enter"))
	current_scene.get_node("Modal").hide()
	assert(current_scene.has_method("LightLibraryTorch"), "Build with tests/Dialogue.targets")
	assert(current_scene.call("LightLibraryTorch"))
	await process_frame
	await process_frame
	assert(lights.get_shader_parameter("torch_on"))
	assert(ResourceLoader.exists("res://assets/ui/repair.svg"))
	click("Library", notice, true)
	await process_frame
	assert(wheel.has_node("Read") and wheel.has_node("Repair"))
	assert(not wheel.has_node("Inspect") and not wheel.has_node("Use"))
	assert(wheel.get_node("Read").tooltip_text in ["Lire", "Read"])
	assert(wheel.get_node("Repair").tooltip_text in ["Réparer", "Repair"])
	current_scene.get_node("Modal").hide()
	for point in [Vector2(643, 478), phone]:
		click("Library", point, true)
		await process_frame
		assert(wheel.has_node("Repair"))
		if point == phone:
			assert(wheel.has_node("Take") and wheel.has_node("Inspect") and not wheel.has_node("Use"))
		current_scene.get_node("Modal").hide()
	for step in [[left, "TurnOn", Vector2.RIGHT], [right, "TurnOn", Vector2.ONE],
			[left, "TurnOff", Vector2.DOWN], [right, "TurnOff", Vector2.ZERO]]:
		await action("Library", step[0], step[1])
		assert(lights.get_shader_parameter("lamps") == step[2], str(step))
		if step[2] == Vector2.RIGHT:
			# The beam must update even though a lamp already provides light.
			assert(lights.get_shader_parameter("torch_on"))
			click("Library", right, true)
			await process_frame
			assert(wheel.has_node("TurnOn"))
			current_scene.call("SwitchLibraryTorch", false)
			await process_frame
			await process_frame
			assert(not lights.get_shader_parameter("torch_on"))
			assert(not wheel.is_visible_in_tree())
			await check_hidden_library_prop(right, "TurnOn")
			await check_hidden_library_prop(phone, "Take")
			current_scene.call("SwitchLibraryTorch", true)
			await process_frame
			await process_frame
			assert(lights.get_shader_parameter("torch_on"))
		elif step[2] == Vector2.ONE:
			current_scene.call("DrainLibraryTorch")
			await process_frame
			await process_frame
		elif step[2] == Vector2.DOWN:
			await check_hidden_library_prop(left, "TurnOn")
		assert(lights.get_shader_parameter("torch_on") == (step[2] == Vector2.RIGHT))
	current_scene.queue_free()
	await process_frame
	OS.delay_msec(150)
	print("OK library notice, repair and four lamp states")
	quit()

func check_door(room, door, opened):
	click(room, door, true)
	await process_frame
	var wheel = current_scene.get_node("Modal/Wheel")
	assert(wheel.has_node("Open") != opened)
	assert(wheel.has_node("Enter") == opened and wheel.has_node("Close") == opened)
	assert(wheel.has_node("Inspect"))
	wheel.get_node("Inspect").pressed.emit()
	await process_frame
	var speech = current_scene.get_node("Speech")
	assert(speech.visible and not speech.text.is_empty() and not speech.text.contains("opening."))
	await create_timer(5).timeout

func enter_lounge(room, door, threshold):
	await check_door(room, door, true)
	await action(room, door, "Close")
	await check_door(room, door, false)
	await action(room, door, "Open")
	await check_door(room, door, true)
	await action(room, door, "Close")
	var actor = current_scene.get_node(room + "/Party/dave")
	click(room, door)
	var crossed = false
	var deadline = create_timer(5)
	while current_scene.get_node(room).visible and deadline.time_left > 0:
		crossed = crossed or actor.position.distance_to(threshold) < 18
		await process_frame
	assert(crossed and current_scene.get_node("Lounge").visible)
	await create_timer(2).timeout

func exit_lounge(door, threshold, destination):
	var actor = current_scene.get_node("Lounge/Party/dave")
	click("Lounge", door, true)
	await process_frame
	var wheel = current_scene.get_node("Modal/Wheel")
	assert(wheel.has_node("Open") and not wheel.has_node("Enter"))
	current_scene.get_node("Modal").hide()
	click("Lounge", door)
	var deadline = create_timer(20)
	var crossed = false
	while current_scene.get_node("Lounge").visible and deadline.time_left > 0:
		crossed = crossed or actor.position.distance_to(threshold) < 18
		await process_frame
	assert(crossed and current_scene.get_node(destination).visible, destination)

func approach_porch():
	click("Fence", Vector2(125, 915))
	await create_timer(9).timeout
	# Walk within the visible lawn before targeting the initially hidden door.
	click("Yard", Vector2(1040, 800))
	await create_timer(7).timeout
	var yard = current_scene.get_node("Yard")
	assert(yard.visible and Rect2(Vector2.ZERO, current_scene.size).has_point(yard.get_transform() * (yard.get_node("YardLayer").transform * DOOR)))

func intercept(args):
	change_scene_to_file("res://scenes/rooms/room_10.tscn")
	await scene_changed
	await process_frame
	var flee = "--flee" in args
	if not flee:
		await action("Hall", STATUE, "Push")
	key(KEY_2)
	await process_frame
	await approach_porch()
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
	if "--library" in OS.get_cmdline_user_args():
		await check_library()
		return
	if "--panel" in OS.get_cmdline_user_args():
		change_scene_to_file("res://scenes/rooms/room_05.tscn")
		await scene_changed
		await process_frame
		assert(current_scene.call("LightLibraryTorch"))
		await process_frame
		await action("Library", Vector2(255, 456), "TurnOn")
		var opened := false
		var motion := InputEventMouseMotion.new()
		motion.position = current_scene.get_node("Library").get_global_transform_with_canvas() * Vector2(495, 480)
		root.push_input(motion, true)
		await process_frame
		var hover = current_scene.get_node("Target")
		assert(hover.visible and hover.text in ["Panneau", "Panel"])
		click("Library", Vector2(495, 480))
		await create_timer(5).timeout
		assert(current_scene.get_node("Library/Party/dave").position.distance_to(Vector2(570, 690)) < 2)
		for verb in ["Push", "Pull", "Push"]:
			click("Library", Vector2(495, 520), true)
			await process_frame
			var wheel = current_scene.get_node("Modal/Wheel")
			assert(wheel.has_node("Take") == opened)
			current_scene.get_node("Modal").hide()
			click("Library", Vector2(495, 480), true)
			await process_frame
			assert(wheel.has_node("Push") != opened and wheel.has_node("Pull") == opened)
			assert(not wheel.has_node("Open") and not wheel.has_node("Close") and not wheel.has_node("Inspect"))
			wheel.get_node(verb).pressed.emit()
			await create_timer(5).timeout
			opened = not opened
		await action("Library", Vector2(495, 520), "Take")
		click("Library", Vector2(495, 520), true)
		await process_frame
		assert(current_scene.get_node("Modal/Wheel").has_node("Pull"))
		current_scene.get_node("Modal").hide()
		click("Library", Vector2(495, 480))
		await create_timer(2).timeout
		click("Library", Vector2(495, 480), true)
		await process_frame
		assert(current_scene.get_node("Modal/Wheel").has_node("Pull"))
		current_scene.queue_free()
		await process_frame
		OS.delay_msec(150)
		print("OK library panel and cassette")
		quit()
		return
	if "--lounge" in OS.get_cmdline_user_args():
		change_scene_to_file("res://scenes/rooms/room_03.tscn")
		await scene_changed
		await process_frame
		await exit_lounge(Vector2(1470, 430), Vector2(1458, 628), "Library")
		await enter_lounge("Library", Vector2(105, 425), Vector2(105, 605))
		await exit_lounge(Vector2(65, 430), Vector2(80, 628), "Hall")
		await create_timer(2).timeout
		assert(current_scene.get_node("Hall/Party/dave").position.distance_to(Vector2(1370, 735)) < 2)
		await enter_lounge("Hall", Vector2(1461, 434), Vector2(1460, 688))
		await check_door("Lounge", Vector2(65, 430), true)
		await action("Lounge", Vector2(65, 430), "Close")
		await check_door("Lounge", Vector2(65, 430), false)
		assert(current_scene.get_node("Lounge/Party/dave").position.distance_to(Vector2(165, 645)) < 2)
		await action("Lounge", Vector2(65, 430), "Open")
		await action("Lounge", Vector2(65, 430), "Enter")
		await action("Hall", Vector2(1461, 434), "Enter")
		await action("Lounge", Vector2(1470, 430), "Enter")
		await action("Library", Vector2(105, 425), "Enter")
		assert(current_scene.has_node("Lounge/Party/dave"))
		current_scene.queue_free()
		await process_frame
		OS.delay_msec(150)
		print("OK lounge - library - lounge - hall - lounge")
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
	await approach_porch()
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
	await approach_porch()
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

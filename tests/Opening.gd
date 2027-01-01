extends SceneTree

const PANORAMA_ZOOM = 941.0 / 558.0

func _initialize():
	run.call_deferred()

func capture(stage):
	if "--capture" in OS.get_cmdline_user_args():
		await RenderingServer.frame_post_draw
		assert(root.get_texture().get_image().save_png("user://opening_" + stage + ".png") == OK)

func press_key(key):
	var event = InputEventKey.new()
	event.keycode = key
	event.pressed = true
	root.push_input(event)
	event.pressed = false
	root.push_input(event)

func click(target, point, button = MOUSE_BUTTON_LEFT, double_click = false):
	var event = InputEventMouseButton.new()
	event.position = point
	event.button_index = button
	event.double_click = double_click
	event.pressed = true
	if button == MOUSE_BUTTON_RIGHT:
		event.position = target.get_global_transform_with_canvas() * point
		root.push_input(event, true)
		event.pressed = false
		root.push_input(event, true)
		return
	target.gui_input.emit(event)

func run():
	if "--narrative" in OS.get_cmdline_user_args():
		var until = Time.get_ticks_msec() + 180000
		process_frame.connect(func():
			if Time.get_ticks_msec() > until: quit(1))
	else:
		var long_run = "--delivery" in OS.get_cmdline_user_args() or "--exterior" in OS.get_cmdline_user_args()
		create_timer(6000 if long_run else 240, true, false, true).timeout.connect(func(): quit(1))
	var packed = load(ProjectSettings.get_setting("application/run/main_scene"))
	var scene = packed.instantiate()
	var prison_run = "--prison" in OS.get_cmdline_user_args()
	if prison_run:
		scene.StartAt = 6
	root.add_child(scene)
	await process_frame
	if prison_run:
		assert(scene.get_node("Lounge").visible and scene.has_node("Lounge/Party/dave"))
		assert(scene.has_method("CheckPrisonRules"), "Build with tests/Dialogue.targets")
		var prison_check = scene.CheckPrisonRules()
		assert(prison_check == "", str(prison_check))
		scene.queue_free()
		await process_frame
		OS.delay_msec(150)
		print("OK lounge, cassette timing, key ownership, prison door, brick and locks")
		quit(0)
		return
	var menu = scene.get_node("Selection")
	var intro = scene.get_node("Intro")
	assert(menu.visible and not intro.visible)
	assert(menu.get_node("Start").disabled)
	assert(menu.get_node("Language").text == "English")
	assert(check_selection(menu, false))
	menu.get_node("Language").pressed.emit()
	assert(menu.get_node("Language").text == "Français")
	assert(check_selection(menu, true))
	var skip = "--skip" in OS.get_cmdline_user_args()
	if not skip:
		menu.get_node("Language").pressed.emit()
	var lead = "dave"
	for arg in OS.get_cmdline_user_args():
		if arg.begins_with("--actor="):
			lead = arg.trim_prefix("--actor=")
	var friends = ["michael", "wendy"]
	if lead != "dave":
		friends[1] = "bernard" if lead == "michael" else lead
	for friend in friends:
		menu.get_node(friend).pressed.emit()
	await capture("selection")
	menu.get_node("Start").pressed.emit()
	assert(intro.visible and intro.get_node("Card").visible and not menu.visible)
	assert(not menu.get_node("SelectionSound").playing)
	var video = intro.get_node("Video")
	var music = intro.get_node("ThemeMusic")
	var night = scene.get_node("Exterior")
	assert(absf(music.stream.get_length() - 45.0) < 0.1)
	assert(absf(night.stream.get_length() - 90.0) < 0.1)
	assert(not night.playing and not music.playing)
	var fence = scene.get_node("Fence")
	if "--exterior" in OS.get_cmdline_user_args():
		assert(scene.has_method("CheckExteriorClock"), "Build with tests/Dialogue.targets")
		intro.get_node("Skip").pressed.emit()
		night.stop()
		await process_frame
		if "--full-briefing" in OS.get_cmdline_user_args():
			await scene.get_node("SkipBriefing").visibility_changed
		else:
			press_key(KEY_ESCAPE)
		await process_frame
		await check_exterior(scene, lead, skip)
		return
	if "--mailbox" in OS.get_cmdline_user_args() or "--yard" in OS.get_cmdline_user_args():
		intro.get_node("Skip").pressed.emit()
		night.stop()
		await process_frame
		press_key(KEY_ESCAPE)
		await process_frame
		press_key(KEY_3)
		var garden = scene.get_node("Yard")
		await cross_gate(scene, fence, garden, Vector2(125, 915), "Garden" if skip else "Jardin")
		if "--ed" in OS.get_cmdline_user_args():
			await check_ed(scene, garden, skip)
		elif "--yard" in OS.get_cmdline_user_args():
			await check_yard(scene, garden)
		else:
			await check_mailbox(scene, garden)
		return
	if skip or "--menu" in OS.get_cmdline_user_args():
		intro.get_node("Skip").pressed.emit()
	else:
		await video.visibility_changed
		await process_frame
		assert(video.is_playing() and not music.playing and not night.playing)
		await intro.get_node("Credits").visibility_changed
		var credits = intro.get_node("Credits")
		var top = credits.position.y
		await create_timer(0.3).timeout
		assert(credits.visible and credits.position.y < top)
		assert(music.playing and not video.is_playing() and not night.playing)
		assert(credits.get_node("Heading").text == "Jeu original")
		assert(credits.get_child_count() == 7)
		for key in ["production", "design", "programming", "art", "sound", "music"]:
			assert(not credits.get_node(key).text.is_empty())
		var remake = intro.get_node("Remake")
		var title = intro.get_node("Title")
		var subtitle = intro.get_node("Subtitle")
		assert(not remake.visible and not title.visible and not subtitle.visible)
		await create_timer(7).timeout
		await capture("original")
		await remake.visibility_changed
		assert(not credits.visible and remake.visible and not title.visible)
		assert(music.playing and not night.playing)
		assert(remake.get_node("Heading").text == "Remake")
		assert(remake.get_node("Developer").text == "Réalisation et développement · Jaufré Devosse")
		await capture("remake")
		await title.visibility_changed
		assert(not remake.visible and title.visible and not subtitle.visible)
		assert(title.text == "MANIAC MANSION" and title.position.x > 0)
		await subtitle.visibility_changed
		assert(music.playing and not night.playing)
		assert(is_zero_approx(title.position.x) and subtitle.visible and subtitle.position.x > intro.size.x)
		assert(subtitle.text == "Reimagined")
		assert(subtitle.get_theme_font("font").resource_path == "res://assets/fonts/Bungee-Regular.ttf")
		assert(FileAccess.file_exists("res://assets/fonts/OFL.txt"))
		await create_timer(2.8).timeout
		assert(music.playing and music.volume_linear < 1.0)
		var width = title.get_theme_font("font").get_string_size(title.text, HORIZONTAL_ALIGNMENT_LEFT, -1, title.get_theme_font_size("font_size")).x
		assert(subtitle.horizontal_alignment == HORIZONTAL_ALIGNMENT_RIGHT)
		assert(is_equal_approx(subtitle.position.x + subtitle.size.x, (intro.size.x + width) / 2))
		assert(subtitle.position.y > title.position.y + title.size.y)
		await capture("title")
		await fence.visibility_changed
	await process_frame
	assert(fence.visible and not intro.visible and not video.is_playing())
	assert(not scene.has_node("Slot0"))
	video.finished.emit()
	intro.get_node("Skip").pressed.emit()
	assert(not music.playing and night.playing)
	var party = fence.get_node("Party")
	assert(party.get_child_count() == 3)
	await capture("briefing")
	if skip:
		while party.get_child(0).position.x >= 899:
			await process_frame
		press_key(KEY_ESCAPE)
	else:
		await scene.get_node("SkipBriefing").visibility_changed
	await create_timer(0.2).timeout
	check_active(scene, "Dave")
	assert(not music.playing and night.playing)
	for slot in range(3):
		var actor = party.get_child(slot)
		assert(actor.name == ["dave", "michael", "wendy"][slot])
		assert(actor.position.is_equal_approx(Vector2(900 + slot * 205, 915)))
		assert(actor.get_child(0).get_node("AnimationPlayer").current_animation == "idle_front")
	await capture("fence")
	if not await check_overlap(party):
		push_error("Party layers overlap or feet are sorted incorrectly")
		quit(1)
		return
	await check_sign(scene, fence, party, skip)
	for slot in range(3):
		var actor = party.get_child(slot)
		var x = actor.position.x
		assert(is_equal_approx(actor.scale.x, fence.ActorScale * maxf(fence.size.x / fence.texture.get_width(), fence.size.y / fence.texture.get_height())))
		var player = actor.get_child(0).get_node("AnimationPlayer")
		assert(is_equal_approx(player.speed_scale, 1.0))
		press_key(KEY_1 + slot)
		click(fence, Vector2(1660, 900))
		assert(is_equal_approx(player.speed_scale, fence.WalkRate))
		await create_timer(0.15).timeout
		assert(actor.position.x > x)
		if slot < 2:
			assert(is_equal_approx(party.get_child(slot + 1).position.x, 900.0 + (slot + 1) * 205))
	await capture("walk")
	var last = party.get_child(2)
	var target = Vector2(last.position.x - 45, last.position.y)
	click(fence, target)
	await create_timer(0.8).timeout
	assert(last.position.is_equal_approx(target))
	assert(is_equal_approx(last.get_child(0).get_node("AnimationPlayer").speed_scale, 1.0))
	var yard = scene.get_node("Yard")
	var gate = Vector2(125, 915)
	var back = Vector2(1700, 700)
	var garden_name = "Garden" if skip else "Jardin"
	var fence_name = "Fence" if skip else "Clôture"
	var companions = [party.get_child(0), party.get_child(1)]
	await cross_gate(scene, fence, yard, gate, garden_name)
	assert(yard.visible and not fence.visible and party.get_child_count() == 2)
	assert(yard.get_node("Party/wendy") == last)
	assert(last.position.is_equal_approx(Vector2(1590, 866)))
	assert(is_equal_approx(yard.scale.x, PANORAMA_ZOOM))
	assert(is_equal_approx(yard.position.x + yard.size.x * yard.scale.x, scene.size.x))
	assert(not fence.has_node("YardLayer"))
	assert(yard.material.get_shader_parameter("panorama").get_size() == Vector2(2172, 724))
	assert(yard.get_node("YardLayer").use_parent_material)
	assert(yard.material.get_shader_parameter("use_panorama"))
	for zoom in [1.0, PANORAMA_ZOOM]:
		var tap = InputEventScreenTouch.new()
		tap.position = yard.get_global_transform_with_canvas() * last.position
		tap.double_tap = true
		tap.pressed = true
		assert(scene.call("HandleRoomTouch", tap))
		tap.pressed = false
		assert(scene.call("HandleRoomTouch", tap))
		assert(is_equal_approx(yard.scale.x, zoom))
		assert(yard.material.get_shader_parameter("use_panorama") == (zoom > 1))
	await capture("yard")
	click(yard, Vector2(1350, 866), MOUSE_BUTTON_WHEEL_DOWN)
	assert(yard.scale == Vector2.ONE and yard.position == Vector2(40, 0))
	click(yard, Vector2(1350, 866), MOUSE_BUTTON_WHEEL_UP)
	assert(is_equal_approx(yard.scale.x, PANORAMA_ZOOM))
	if "--menu" in OS.get_cmdline_user_args():
		await check_menu(scene, skip)
		return
	check_inventory_only(scene, yard, Vector2(1350, 866))
	click(yard, Vector2(875, 550), MOUSE_BUTTON_RIGHT)
	var wheel = scene.get_node("Modal/Wheel")
	assert(wheel.is_visible_in_tree() and wheel.get_child_count() == 5)
	assert(wheel.size.x <= 216 and wheel.size.x == wheel.size.y)
	assert(wheel.get_node("Open").tooltip_text == ("Open" if skip else "Ouvrir"))
	assert(wheel.get_node("Inspect").tooltip_text == ("Inspect" if skip else "Examiner"))
	assert(wheel.get_node("Inventory").tooltip_text == ("Inventory" if skip else "Inventaire"))
	await capture("door_wheel")
	var inspect_click = InputEventMouseButton.new()
	inspect_click.position = wheel.get_global_transform_with_canvas() * (wheel.size / 2 + Vector2(57, -41))
	inspect_click.button_index = MOUSE_BUTTON_LEFT
	inspect_click.pressed = true
	root.push_input(inspect_click, true)
	inspect_click.pressed = false
	root.push_input(inspect_click, true)
	await process_frame
	assert(not scene.get_node("Modal").visible and scene.get_node("Speech").visible)
	press_key(KEY_1)
	assert(fence.visible)
	check_active(scene, "Dave")
	press_key(KEY_3)
	assert(yard.visible and last.position.is_equal_approx(Vector2(1590, 866)))
	click(yard, Vector2(1350, 866))
	await create_timer(0.2).timeout
	assert(last.position.x < 1590)
	var positions = [companions[0].position, companions[1].position]
	await cross_gate(scene, yard, fence, back, fence_name)
	assert(party.get_node("wendy") == last and party.get_child_count() == 3)
	assert(last.position.is_equal_approx(Vector2(125, 915)))
	assert(yard.get_node("Party").get_child_count() == 0)
	# The second press reaches the newly visible room.
	await cross_gate(scene, fence, yard, gate, garden_name, true)
	assert(last.position.is_equal_approx(Vector2(1590, 866)))
	await cross_gate(scene, yard, fence, back, fence_name, true)
	assert(last.position.is_equal_approx(Vector2(125, 915)))
	for i in range(2):
		assert(companions[i].get_parent() == party and companions[i].position == positions[i])
	check_active(scene, "Wendy")
	scene.get_node("Exterior").stop()
	scene.queue_free()
	await process_frame
	if "--credits" in OS.get_cmdline_user_args():
		await check_credit_skips(packed)
	if "--pairs" in OS.get_cmdline_user_args():
		await check_briefings(packed)
	OS.delay_msec(150) # Allow exterior audio playback to release after the last scene.
	print("OK opening, translations, sign, inventory, round trips and walking")
	quit(0)

func room_touch(scene, yard, point, pressed, index = 0):
	var touch = InputEventScreenTouch.new()
	touch.position = yard.get_global_transform_with_canvas() * point
	touch.index = index
	touch.pressed = pressed
	assert(scene.call("HandleRoomTouch", touch))

func check_touch(scene, yard):
	var layer = yard.get_node("YardLayer")
	var actor = yard.get_node("Party/wendy")
	var ground = layer.transform * Vector2(1280, 800)
	var start = actor.position
	room_touch(scene, yard, ground, true)
	var drag = InputEventScreenDrag.new()
	drag.position = yard.get_global_transform_with_canvas() * (ground + Vector2(60, 0))
	assert(scene.call("HandleRoomTouch", drag))
	room_touch(scene, yard, ground, false)
	room_touch(scene, yard, ground, true)
	room_touch(scene, yard, ground, true, 1)
	room_touch(scene, yard, ground, false, 1)
	room_touch(scene, yard, ground, false)
	room_touch(scene, yard, ground, true)
	scene.call("Fit")
	room_touch(scene, yard, ground, false)
	await create_timer(0.7).timeout
	assert(actor.position == start and not scene.get_node("Modal").visible)
	var bell = layer.transform * Vector2(919, 536)
	room_touch(scene, yard, bell, true)
	await create_timer(0.7).timeout
	room_touch(scene, yard, bell, false)
	assert(scene.get_node("Modal/Wheel/Ring").is_visible_in_tree() and actor.position == start)
	press_key(KEY_ESCAPE)
	room_touch(scene, yard, ground, true)
	room_touch(scene, yard, ground, false)
	await create_timer(5).timeout
	assert(actor.position.distance_to(ground) < 1)
	print("OK touch drag, multitouch, resize, hold, release, tap")

func check_facade(panel, layer):
	var left = 40 + layer.transform.x.x * 210
	var right = 40 + layer.transform.x.x * 1444
	assert(absf(panel.global_position.x - left) < 1)
	assert(absf(panel.global_position.x + panel.size.x - right) < 1)

func select_line(list: ItemList, index: int):
	var point = list.get_global_transform_with_canvas() * list.get_item_rect(index).get_center()
	var motion = InputEventMouseMotion.new()
	motion.position = point
	root.push_input(motion, true)
	var event = InputEventMouseButton.new()
	event.position = point
	event.button_index = MOUSE_BUTTON_LEFT
	event.pressed = true
	root.push_input(event, true)
	event.pressed = false
	root.push_input(event, true)
	await process_frame

func wait_interior(scene, visible, seconds):
	var view = scene.get_node("EdInterior")
	var limit = create_timer(seconds)
	while view.visible != visible and limit.time_left > 0:
		await process_frame
	assert(view.visible == visible)
	return view

func wait_ed_outside(scene, yard, seconds):
	var limit = create_timer(seconds)
	while not yard.has_node("Party/weird_ed") and limit.time_left > 0:
		await process_frame
	assert(yard.has_node("Party/weird_ed") and not scene.get_node("EdInterior").visible)

func check_ed_rooms(scene, english):
	var view = scene.get_node("EdInterior")
	var rooms = [38, 12, 13, 11, 10]
	for step in range(rooms.size()):
		scene.call("PrepareFollow", step)
		if step == 0:
			await create_timer(2.8).timeout
			room_touch(scene, scene.get_node("Yard"), Vector2(920, 740), true)
		await wait_interior(scene, true, 3.2)
		if step == 0:
			var release = InputEventScreenTouch.new()
			release.pressed = false
			root.push_input(release, true)
		assert(view.texture.resource_path.ends_with("room_%d.png" % rooms[step]))
		assert(view.get_node("Line").text.is_empty())
		await create_timer(.5).timeout
		await capture("ed_room_%d" % rooms[step])
		if rooms[step] == 10:
			await create_timer(1.2).timeout
			assert(view.visible and view.get_node("Line").text.is_empty())
			await wait_interior(scene, false, .5)
			assert(view.get_node("Line").text.is_empty())
			scene.call("FinishFollow")
			continue
		await create_timer(1.6).timeout
		assert(view.get_node("Line").text.contains("I’m on my way!" if english else "J’arrive"))
		await capture("ed_reply_%d" % rooms[step])
		await create_timer(2).timeout
		assert(view.visible and view.get_node("Line").text.is_empty())
		press_key(KEY_ESCAPE)
		await wait_interior(scene, false, .2)
		scene.call("FinishFollow")
		if step == 0:
			var yard = scene.get_node("Yard")
			var bell = yard.get_node("YardLayer").transform * Vector2(919, 536)
			room_touch(scene, yard, bell, true)
			await create_timer(.7).timeout
			room_touch(scene, yard, bell, false)
			assert(scene.get_node("Modal/Wheel/Ring").is_visible_in_tree())
			press_key(KEY_ESCAPE)
	print("OK Ed 38, 12, 13, 11, 10")

func check_ed(scene, yard, english):
	await check_touch(scene, yard)
	var layer = yard.get_node("YardLayer")
	var wheel = scene.get_node("Modal/Wheel")
	click(scene, Vector2(900, 300), MOUSE_BUTTON_RIGHT)
	wheel.get_node("Options").pressed.emit()
	assert(scene.has_node("Options") and not scene.get_node("Options").find_child("History", true, false))
	press_key(KEY_ESCAPE)
	await process_frame
	click(yard, layer.transform * Vector2(919, 536), MOUSE_BUTTON_RIGHT)
	wheel.get_node("Ring").pressed.emit()
	var bell = scene.get_node("Doorbell")
	var deadline = create_timer(12)
	while not bell.playing and deadline.time_left > 0:
		await process_frame
	assert(bell.playing)
	bell.stop()
	var interior = scene.get_node("EdInterior")
	await create_timer(1.25).timeout
	click(yard, layer.transform * Vector2(919, 536), MOUSE_BUTTON_RIGHT)
	wheel.get_node("Ring").pressed.emit()
	await create_timer(1.6).timeout
	assert(bell.playing)
	bell.stop()
	assert(not interior.visible and not yard.has_node("Party/weird_ed"))
	await wait_interior(scene, true, .3)
	assert(interior.texture.resource_path == "res://assets/rooms/room_26.png")
	assert(interior.get_node("Passage/Door").texture == interior.texture)
	assert(interior.get_node("Line").text.contains("Was that the bell?" if english else "Tiens, la sonnette"))
	await capture("ed_room_26")
	await create_timer(2.2).timeout
	assert(interior.get_node("Line").text.contains("Could that be my parcel?" if english else "Mon colis"))
	await capture("ed_bedroom_walk")
	await create_timer(3.08).timeout
	await capture("ed_contact")
	await create_timer(.27).timeout
	var door = interior.get_node("Passage/Door")
	assert(door.polygon[0].x > 1160 and door.polygon[1] == Vector2(1404, 208))
	await capture("ed_bedroom_door")
	await create_timer(1.3).timeout
	await capture("ed_cross")
	await create_timer(.4).timeout
	await capture("ed_close")
	await create_timer(.4).timeout
	assert(interior.texture.resource_path.ends_with("room_38.png"))
	assert(not interior.get_node("Passage").visible)
	await create_timer(2).timeout
	assert(interior.get_node("Line").text.contains("I’m on my way!" if english else "J’arrive"))
	# Absolute route times sampled after the first 2.15 s of travel.
	var route_limit = create_timer(42)
	for sample in [[4.8, 38], [7, 12], [14.7, 12], [17, 13], [25, 13], [26.5, 13], [27.3, 11], [31.5, 11], [34, 10], [40.8, 10]]:
		while scene.call("RouteTime") < sample[0] and route_limit.time_left > 0:
			await process_frame
		assert(interior.visible and interior.texture.resource_path.ends_with("room_%d.png" % sample[1]))
		assert(interior.get_node("Line").text.is_empty())
		if sample[1] in [13, 11]:
			assert(interior.get_node("Passage").visible)
			if sample[0] == 25:
				assert(interior.get_node("Wheel").rotation > 0)
			if sample[0] == 26.5:
				assert(door.polygon[1].x < 400)
		await capture("ed_route_%s" % sample[0])
	await wait_interior(scene, false, .6)
	assert(yard.visible and not scene.has_node("Options"))
	await create_timer(.8).timeout
	assert(not yard.has_node("Party/weird_ed"))
	await wait_ed_outside(scene, yard, .4)
	deadline = create_timer(6)
	var visitor = yard.get_node("Party/weird_ed")
	assert(not visitor.visible)
	while not visitor.visible and deadline.time_left > 0:
		await process_frame
	assert(layer.VisitDoor == 1 and visitor.position.x < (layer.transform * Vector2(820, 625)).x)
	await capture("ed_open")
	await create_timer(.4).timeout
	await capture("ed_step")
	while layer.VisitDoor > 0 and deadline.time_left > 0:
		await process_frame
	assert(layer.VisitDoor == 0 and visitor.position.distance_to(layer.transform * Vector2(810, 625)) < 1)
	await capture("ed_out")
	if "--narrative" in OS.get_cmdline_user_args():
		await check_narrative(scene, yard, layer, wheel, english)
		return
	if scene.has_method("ConfigureTestModel"):
		scene.call("ConfigureTestModel", false)
	for turn in range(2):
		click(yard, layer.transform * Vector2(810, 500), MOUSE_BUTTON_RIGHT)
		assert(wheel.has_node("Talk"))
		wheel.get_node("Talk").pressed.emit()
		await create_timer(2).timeout
		var panel = scene.get_node("Dialogue")
		var history = panel.find_child("History", true, false)
		var choices = panel.find_child("Choices", true, false)
		assert(choices is ItemList and choices.is_visible_in_tree())
		var goodbye = "Goodbye, Commander!" if english else "Au revoir, commandant !"
		if turn == 0:
			assert(choices.item_count == 3 and choices.get_item_metadata(0) == "polite")
			assert(not history.is_visible_in_tree())
			check_facade(panel, layer)
			var hover = InputEventMouseMotion.new()
			hover.position = choices.get_global_transform_with_canvas() * choices.get_item_rect(1).get_center()
			root.push_input(hover, true)
			await process_frame
			assert(choices.get_item_icon(1) != choices.get_item_icon(0))
			await capture("classic")
			await select_line(choices, 0)
		assert(choices.item_count == 2 and choices.get_item_metadata(0) == "prank")
		assert(choices.get_item_text(1) == goodbye)
		assert(panel.find_child("Answer", true, false).text.contains("inspection"))
		assert(history.get_parsed_text().contains("inspection"))
		assert(history.get_parsed_text().contains("Commander" if english else "commandant"))
		if turn == 0:
			press_key(KEY_ESCAPE)
		else:
			await select_line(choices, 0)
			assert(choices.item_count == 1 and choices.get_item_text(0) == goodbye)
			choices.select(0)
			press_key(KEY_ENTER)
		await process_frame
		assert(not scene.has_node("Dialogue"))
	if "--dialogue-ui" in OS.get_cmdline_user_args():
		scene.call("ConfigureTestModel", true)
		click(yard, layer.transform * Vector2(810, 500), MOUSE_BUTTON_RIGHT)
		wheel.get_node("Talk").pressed.emit()
		await create_timer(2).timeout
		var dialog = scene.get_node("Dialogue")
		var log_view = dialog.find_child("History", true, false)
		var field = dialog.find_children("*", "LineEdit", true, false)[0]
		var arrow = dialog.find_child("ResizeHistory", true, false)
		assert(field.is_visible_in_tree() and log_view.is_visible_in_tree())
		assert(not dialog.find_child("Choices", true, false).is_visible_in_tree())
		var bottom = field.global_position.y
		var compact = log_view.size.y
		await capture("ai")
		arrow.button_pressed = true
		await process_frame
		await process_frame
		check_facade(dialog, layer)
		assert(log_view.size.y == compact * 2 and field.global_position.y == bottom)
		await capture("expanded")
		arrow.button_pressed = false
		await process_frame
		await process_frame
		assert(log_view.size.y == compact and field.global_position.y == bottom)
		press_key(KEY_ESCAPE)
		await process_frame
		scene.call("ConfigureTestModel", false)
		print("OK dialogue UI")
	deadline = create_timer(17)
	while layer.VisitDoor < 1 and deadline.time_left > 0:
		await process_frame
	assert(layer.VisitDoor == 1 and visitor.visible)
	while visitor.visible and deadline.time_left > 0:
		await process_frame
	assert(visitor.position.y < (layer.transform * Vector2(800, 610)).y)
	await create_timer(.6).timeout
	assert(layer.VisitDoor == 0 and not yard.has_node("Party/weird_ed"))
	print("OK Ed, classic, history, departure ", english)
	if "--rooms" in OS.get_cmdline_user_args():
		await check_ed_rooms(scene, english)
	if "--delivery" in OS.get_cmdline_user_args():
		scene.call("PrepareDelivery")
		interior = await wait_interior(scene, true, 12)
		assert(interior.get_node("Line").text.contains("Again?" if english else "Encore ?"))
		press_key(KEY_ESCAPE)
		await process_frame
		assert(not interior.visible and not scene.has_node("Options"))
		await wait_ed_outside(scene, yard, 43)
		deadline = create_timer(6)
		while (not yard.get_node("Party/weird_ed").visible or layer.VisitDoor > 0) and deadline.time_left > 0:
			await process_frame
		assert(layer.VisitDoor == 0 and not scene.call("EdCollected"))
		var live = OS.get_environment("ED_TEST_LIVE") == "1"
		if live:
			scene.call("ConfigureTestModel", true)
		click(yard, layer.transform * Vector2(810, 500), MOUSE_BUTTON_RIGHT)
		wheel.get_node("Talk").pressed.emit()
		await create_timer(2).timeout
		var panel = scene.get_node("Dialogue")
		var choices = panel.find_child("Choices", true, false)
		assert(choices.item_count == 2 and choices.get_item_metadata(0) == "parcel")
		if not live:
			await select_line(choices, 0)
			assert(choices.item_count == 1 and scene.call("LastIntent") == "parcel")
		if live:
			var field = panel.find_children("*", "LineEdit", true, false)[0]
			assert(field.is_visible_in_tree())
			field.text = "Hi!" if english else "Salut !"
			var history = panel.find_child("History", true, false)
			var before = history.get_parsed_text()
			panel.find_child("send", true, false).pressed.emit()
			var until = Time.get_ticks_msec() + 18000
			while history.get_parsed_text() == before and Time.get_ticks_msec() < until:
				await process_frame
			assert(history.get_parsed_text() != before)
			print("OK LM Studio UI ", history.get_parsed_text().trim_prefix(before))
		press_key(KEY_ESCAPE)
		await create_timer(50).timeout
		assert(not yard.has_node("Party/weird_ed") and scene.call("EdCollected"))
		print("OK EXT-04 automatic visit and parcel contact")
	if "--rooms" in OS.get_cmdline_user_args() and "--delivery" not in OS.get_cmdline_user_args():
		scene.call("PrepareFollow", 0)
		await wait_interior(scene, true, 3.2)
		scene.call("RestartDuringFollow")
		await process_frame
		await process_frame
		var fresh = root.get_child(root.get_child_count() - 1)
		assert(fresh.get_node("Selection").visible and fresh.call("FreshBell"))
		print("OK restart during follow")
	quit()

# Test-only build with Dialogue.targets. Hit the visible prop through the
# projected room and the actual wheel, including when a new actor is selected.
const OBJECTS = {
	"mat": Vector2(755, 621), "key": Vector2(766, 619), "door": Vector2(749, 533),
	"mailbox": Vector2(28, 618), "flag": Vector2(61, 630), "inside": Vector2(88, 638),
	"parcel": Vector2(112, 700), "vent": Vector2(1073, 663), "raised": Vector2(1073, 640),
	"bell": Vector2(919, 536),
	"left": Vector2(591, 670), "right": Vector2(1042, 670), "moon": Vector2(1500, 130),
	"tower": Vector2(510, 200), "windows": Vector2(650, 540), "lights": Vector2(711, 410),
	"steps": Vector2(803, 662), "wall": Vector2(407, 640), "back": Vector2(1560, 644)
}

var exterior_text
var animation

func context(scene, id):
	var yard = scene.get_node("Yard")
	var point = yard.get_node("YardLayer").transform * OBJECTS[id]
	click(yard, point, MOUSE_BUTTON_RIGHT)
	var wheel = scene.get_node("Modal/Wheel")
	assert(wheel.is_visible_in_tree(), id)
	return wheel

func option(scene, id, verb, available = true):
	var wheel = context(scene, id)
	assert(wheel.has_node(verb) == available, id + "/" + verb)
	press_key(KEY_ESCAPE)

func choose_action(scene, id, verb):
	var wheel = context(scene, id)
	var sector = wheel.get_node(verb)
	assert(sector != null, id + "/" + verb)
	var suffix = verb.left(1).to_lower() + verb.substr(1)

	assert(sector.tooltip_text == exterior_text.get_message("opening.yard." + suffix))
	sector.pressed.emit()
	# A stale second signal after the wheel closes must have no effect.
	sector.pressed.emit()

func speech_line(scene, suffix):
	var text = exterior_text.get_message("opening.yard." + suffix)
	var line = scene.get_node("Speech")
	assert(not text.is_empty() and line.visible and line.text.ends_with(text), suffix + " -> " + line.text)

func act(scene, actor, id, verb, reply = "", interrupt = false):
	choose_action(scene, id, verb)
	var deadline = create_timer(32)
	while scene.call("ApproachingProp") and deadline.time_left > 0:
		await process_frame
	assert(deadline.time_left > 0, id + "/" + verb)
	if scene.call("HandlingProp"):
		if interrupt:
			# Switch before the 420 ms contact, then repeat from the exact approach point.
			await create_timer(0.13).timeout
			press_key(KEY_1 if actor != "dave" else KEY_2)
			assert(not scene.call("HandlingProp"))
			press_key(exterior_key)
			option(scene, id, verb)
			choose_action(scene, id, verb)
			await process_frame
			while scene.call("ApproachingProp") and deadline.time_left > 0:
				await process_frame
			assert(scene.call("HandlingProp"), verb)
			if animation != null:
				await animation.check(scene, scene.get_node("Yard/Party/" + actor), verb.left(1).to_lower() + verb.substr(1), true)
			else:
				await create_timer(0.56).timeout
			press_key(KEY_1 if actor != "dave" else KEY_2)
			assert(not scene.call("HandlingProp"))
			press_key(exterior_key)
			return
		if animation != null:
			await animation.check(scene, scene.get_node("Yard/Party/" + actor), verb.left(1).to_lower() + verb.substr(1), false, id == "raised")
		while scene.call("HandlingProp") and deadline.time_left > 0:
			await process_frame
		assert(scene.call("ExteriorAtRest"), id + "/" + verb)
	else:
		assert(verb == "Inspect" or not reply.is_empty(), "Missing gesture " + id + "/" + verb)
	if not reply.is_empty():
		speech_line(scene, reply)

var exterior_key

func passage(scene, entering):
	var yard = scene.get_node("Yard")
	var fence = scene.get_node("Fence")
	var source = fence if entering else yard
	var point = Vector2(125, 915) if entering else yard.get_node("YardLayer").transform * OBJECTS.back
	click(source, point)
	click(source, point, MOUSE_BUTTON_LEFT, true)
	var deadline = create_timer(30)
	while source.visible and deadline.time_left > 0:
		await process_frame
	assert(not source.visible and (yard.visible if entering else fence.visible))

func check_exterior(scene, lead, english):
	var clock_error = scene.call("CheckExteriorClock")
	assert(clock_error == "", "EXT-01/04 " + clock_error)
	assert(scene.call("CheckLetterRequirements"), "EXT-03")
	if "--gestures" in OS.get_cmdline_user_args():
		var script = GDScript.new()
		var path = ProjectSettings.globalize_path("res://").path_join("../tests/YardAnimation.gd").simplify_path()
		script.source_code = FileAccess.get_file_as_string(path)
		var error = script.reload()
		assert(not script.source_code.is_empty() and error == OK, path)
		animation = script.new()
	exterior_text = load("res://localization/%s.text.translation" % ("en" if english else "fr"))
	var fence = scene.get_node("Fence")
	var yard = scene.get_node("Yard")
	var friend = "bernard" if lead == "michael" else "michael"
	var third = KEY_3 if lead == "dave" else KEY_1
	exterior_key = KEY_1 if lead == "dave" else (KEY_2 if lead == "michael" else KEY_3)
	var friend_key = KEY_3 if lead == "michael" else KEY_2
	press_key(exterior_key)
	var actor = fence.get_node("Party/" + lead)
	var sign = Vector2(250, 560)
	for x in [570, 150, 166]:
		click(fence, Vector2(x, 915))
		var deadline = create_timer(15)
		while not scene.call("ExteriorAtRest") and deadline.time_left > 0:
			await process_frame
		var feet = actor.position
		var facing = scene.call("LookDirection")
		click(fence, sign, MOUSE_BUTTON_RIGHT)
		scene.get_node("Modal/Wheel/Read").pressed.emit()
		assert(scene.call("LookDirection") == ("Left" if x > 166 else ("Right" if x < 166 else facing)))
		await create_timer(12).timeout
		assert(actor.position == feet and not scene.get_node("Speech").visible)
		assert(actor.get_child(0).get_node("AnimationPlayer").current_animation.begins_with("idle"))
		assert(scene.call("BagItems") == "")
	await passage(scene, true)
	# Before the prepared delivery, the painted parcel must have no interaction.
	check_inventory_only(scene, yard, yard.get_node("YardLayer").transform * OBJECTS.parcel)
	# C: change rooms during the walk, before the gesture even starts.
	choose_action(scene, "mat", "Turn")
	await create_timer(0.25).timeout
	assert(scene.call("ApproachingProp"))
	press_key(friend_key)
	var stopped = actor.position
	await create_timer(0.8).timeout
	press_key(exterior_key)
	assert(actor.position == stopped and scene.call("ExteriorAtRest"))
	option(scene, "mat", "Turn")
	await act(scene, lead, "door", "Open", "locked")
	option(scene, "key", "Take", false)
	# Temporarily hide a gesture dependency at the approach point, then restore it.
	var forearm = actor.get_child(0).get_node("Skeleton/Hip/Chest/ArmR/ForearmR")
	forearm.name = "MissingForearm"
	await act(scene, lead, "mat", "Turn", "unavailable")
	forearm.name = "ForearmR"
	option(scene, "mat", "Turn")
	assert(scene.call("BagItems") == "")
	await act(scene, lead, "mat", "Turn", "", true)
	check_inventory_only(scene, yard, yard.get_node("YardLayer").transform * Vector2(795, 618))
	await passage(scene, false)
	press_key(friend_key)
	await passage(scene, true)
	await act(scene, friend, "key", "Take")
	assert(scene.call("BagItems") == "key")
	press_key(exterior_key)
	assert(scene.call("BagItems") == "")
	await passage(scene, true)
	await act(scene, lead, "door", "Open", "locked")
	press_key(friend_key)
	# D: transfer before the first unlock. The old owner must still get a refusal.
	await act(scene, friend, "mailbox", "Open", "empty")
	await act(scene, friend, "mailbox", "DepositKey")
	await act(scene, friend, "mailbox", "Close")
	await act(scene, friend, "flag", "Raise")
	assert(scene.call("BagItems") == "")
	press_key(exterior_key)
	option(scene, "inside", "Take", false)
	await act(scene, lead, "flag", "Lower", "", true)
	await act(scene, lead, "mailbox", "Open", "keyInside")
	await act(scene, lead, "inside", "Take", "", true)
	assert(scene.call("BagItems") == "key")
	press_key(friend_key)
	await act(scene, friend, "door", "Open", "locked")
	press_key(exterior_key)
	await act(scene, lead, "door", "Unlock")
	assert(scene.call("BagItems") == "key")
	press_key(friend_key)
	await act(scene, friend, "door", "Inspect", "threshold")
	await act(scene, friend, "door", "Close")
	press_key(exterior_key)
	await act(scene, lead, "mailbox", "DepositKey", "", true)
	press_key(friend_key)
	await act(scene, friend, "inside", "Take")
	await act(scene, friend, "door", "Open")
	assert(scene.call("BagItems") == "key")
	press_key(exterior_key)
	await act(scene, lead, "door", "Inspect", "threshold")
	await act(scene, lead, "door", "Close", "", true)
	press_key(third)
	await passage(scene, true)
	var third_name = str(yard.get_node("Party").get_child(2).name)
	await act(scene, third_name, "door", "Open")
	await act(scene, third_name, "door", "Close")
	press_key(friend_key)
	await act(scene, friend, "mailbox", "DepositKey")
	assert(scene.call("BagItems") == "")
	await act(scene, friend, "mailbox", "Close")
	await act(scene, friend, "flag", "Raise")
	press_key(exterior_key)
	option(scene, "inside", "Take", false)
	await act(scene, lead, "flag", "Lower")
	await act(scene, lead, "mailbox", "Open", "keyInside")
	await act(scene, lead, "inside", "Take")
	assert(scene.call("BagItems") == "key")
	await act(scene, lead, "mailbox", "DepositKey", "", true)
	await act(scene, lead, "mailbox", "Close", "", true)
	await act(scene, lead, "flag", "Raise", "", true)
	await act(scene, lead, "mailbox", "Open", "", true)
	await act(scene, lead, "inside", "Take")
	await act(scene, lead, "door", "Open")
	await act(scene, lead, "door", "Close")
	await check_props(scene, lead, friend_key)
	scene.queue_free()
	await process_frame
	OS.delay_msec(150)
	print("OK exterior scripted interactions and prepared states ", lead, " EN" if english else " FR")
	quit()

func check_props(scene, lead, friend_key):
	var yard = scene.get_node("Yard")
	var fence = scene.get_node("Fence")
	var actor = yard.get_node("Party/" + lead)
	for id in ["moon", "tower", "windows", "lights", "steps", "wall", "back", "bell", "flag", "vent"]:
		var feet = actor.position
		await act(scene, lead, id, "Inspect", id + ".look")
		assert(actor.position == feet)
	for id in ["left", "right"]:
		await act(scene, lead, id, "Inspect", "shrubs.look")
		await act(scene, lead, id, "Part", "rustle")
	await act(scene, lead, "vent", "Tap", "echo")
	await act(scene, lead, "vent", "Open", "rust")
	option(scene, "vent", "Open")
	option(scene, "raised", "Tap", false)
	assert(scene.call("PrepareGardenDelay"))
	press_key(friend_key)
	await passage(scene, false)
	assert(yard.has_node("Party/" + lead))
	var waiting_feet = actor.position
	assert(scene.call("PrepareFenceRetry"))
	press_key(exterior_key)
	assert(yard.visible and actor.position == waiting_feet)
	await act(scene, lead, "parcel", "Inspect", "label")
	press_key(friend_key)
	await passage(scene, true)
	press_key(exterior_key)
	scene.call("PrepareExterior")
	await act(scene, lead, "vent", "Open")
	await act(scene, lead, "raised", "Inspect", "vent.look")
	await act(scene, lead, "raised", "Tap", "echo")
	option(scene, "vent", "Close")
	await act(scene, lead, "raised", "Close", "", true)
	option(scene, "raised", "Tap", false)
	scene.call("PrepareFromBelow")
	await act(scene, lead, "raised", "Close")
	press_key(friend_key)
	var other = "bernard" if lead == "michael" else "michael"
	await act(scene, other, "vent", "Open", "rust")
	scene.call("PrepareTools")
	await act(scene, other, "vent", "Open")
	press_key(exterior_key)
	await act(scene, lead, "vent", "Close")
	await act(scene, lead, "parcel", "Inspect", "label")
	await act(scene, lead, "parcel", "Turn", "", true)
	await act(scene, lead, "parcel", "Inspect", "scribble." + lead)
	await capture("exterior_" + lead)
	await passage(scene, false)
	check_inventory_only(scene, fence, Vector2(115, 700))
	await passage(scene, true)
	await act(scene, lead, "parcel", "Inspect", "scribble." + lead)
	await act(scene, lead, "parcel", "Turn")
	await act(scene, lead, "parcel", "Inspect", "label")
	await act(scene, lead, "parcel", "Turn")
	# Leave Ed's scheduled visit to --delivery. Ring after the other gestures.
	await act(scene, lead, "parcel", "Detach")
	option(scene, "parcel", "Detach", false)
	await act(scene, lead, "parcel", "Take")
	assert(scene.call("BagItems") == "key,parcel,stamps,letter")
	option(scene, "parcel", "Take", false)
	press_key(friend_key)
	assert(scene.call("BagItems") == "")
	option(scene, "mailbox", "Send", false)
	press_key(exterior_key)
	await act(scene, lead, "mailbox", "Send", "unsent")
	context(scene, "mailbox").get_node("Inventory").pressed.emit()
	var bag = scene.get_node("Modal/Bag")
	assert(bag.get_node("Stamp").is_visible_in_tree() and not bag.get_node("Detach").visible)
	bag.get_node("Stamp").pressed.emit()
	assert(not bag.get_node("Stamp").visible)
	press_key(KEY_ESCAPE)
	await act(scene, lead, "mailbox", "Send", "", true)
	option(scene, "mailbox", "Send", false)
	assert(scene.call("BagItems") == "key,parcel")
	# Departure requires a closed box AND the raised flag.
	await passage(scene, false)
	assert(not scene.call("LetterSent"))
	await passage(scene, true)
	await act(scene, lead, "mailbox", "Inspect", "letterInside")
	await act(scene, lead, "flag", "Lower")
	await act(scene, lead, "mailbox", "Close")
	await passage(scene, false)
	assert(not scene.call("LetterSent"))
	await passage(scene, true)
	await act(scene, lead, "flag", "Raise")
	await passage(scene, false)
	assert(scene.call("LetterSent"))
	await passage(scene, true)
	await act(scene, lead, "mailbox", "Open", "empty")
	option(scene, "mailbox", "Send", false)
	option(scene, "parcel", "Take", false)
	assert(scene.call("BagItems") == "key,parcel")
	await act(scene, lead, "bell", "Ring")
	assert(scene.get_node("Doorbell").playing)

func check_yard(scene, yard):
	var actor = yard.get_node("Party/wendy")
	var layer = yard.get_node("YardLayer")
	var wheel = scene.get_node("Modal/Wheel")
	var fixed_y = yard.position.y
	assert(is_equal_approx(fixed_y + yard.size.y * yard.scale.y, scene.size.y))
	# Click the exposed left door leaf. Ed stands in front of the centre during his visit.
	for step in [
		[Vector2(1280, 690), "", Vector2(1280, 690)],
		[Vector2(350, 690), "", Vector2(350, 690)],
		[Vector2(591, 670), "Part", Vector2(536, 705)],
		[Vector2(919, 536), "Ring", Vector2(864, 625)],
		[Vector2(754, 621), "Turn", Vector2(826, 627)],
		[Vector2(773, 619), "Take", Vector2(821, 627)],
		[Vector2(749, 533), "Unlock", Vector2(751, 625)],
		[Vector2(749, 533), "Close", Vector2(801, 625)],
		[Vector2(350, 790), "", Vector2(350, 790)],
		[Vector2(749, 533), "Open", Vector2(751, 625)],
		[Vector2(1042, 670), "Part", Vector2(1097, 705)]
	]:
		var point = layer.transform * step[0]
		if step[1] == "":
			click(yard, point)
		else:
			click(yard, point, MOUSE_BUTTON_RIGHT)
			assert(wheel.is_visible_in_tree() and wheel.has_node(step[1]), step[1])
			wheel.get_node(step[1]).pressed.emit()
		if step[1] == "Take":
			click(yard, layer.transform * Vector2(749, 533), MOUSE_BUTTON_RIGHT)
			wheel.get_node("Inventory").pressed.emit()
		if step[1] == "Unlock":
			click(yard, point, MOUSE_BUTTON_RIGHT)
			assert(wheel.is_visible_in_tree() and wheel.has_node("Unlock"))
		if step[1] == "Open":
			await create_timer(0.15).timeout
			click(yard, layer.transform * Vector2(1280, 850), MOUSE_BUTTON_RIGHT)
			assert(wheel.is_visible_in_tree())
			wheel.get_node("Inventory").pressed.emit()
			assert(scene.get_node("Modal/Bag").is_visible_in_tree())
		var deadline = create_timer(20)
		while deadline.time_left > 0:
			await process_frame
			assert(is_equal_approx(yard.position.y, fixed_y))
			var feet = layer.transform.affine_inverse() * actor.position
			if step[1] in ["Take", "Unlock", "Close"]:
				assert(feet.y < 631)
			if (feet.x >= 610 and feet.x <= 690) or (feet.x >= 960 and feet.x <= 1030):
				assert(feet.y >= 714)
			if feet.distance_to(step[2]) < 0.1:
				break
		assert(actor.position.distance_to(layer.transform * step[2]) < 0.2)
		if step[1] == "Ring":
			assert(not scene.get_node("Doorbell").playing)
			await create_timer(0.65).timeout
			assert(scene.get_node("Doorbell").playing)
			scene.get_node("Doorbell").stop()
			await wait_interior(scene, true, 3)
			press_key(KEY_ESCAPE)
			assert(not scene.get_node("EdInterior").visible)
		await create_timer(2).timeout
		if step[1] == "Unlock":
			assert(wheel.is_visible_in_tree() and wheel.has_node("Close") and not wheel.has_node("Unlock"))
			press_key(KEY_ESCAPE)
		var screen_feet = yard.get_transform() * actor.position
		assert(Rect2(Vector2.ZERO, scene.size).has_point(screen_feet))
		if step[1] == "Turn":
			assert(absf(screen_feet.x - scene.size.x / 2) < 1)
		await capture("yard_" + str(step[2].x))
		if step[1] == "Take":
			var bag = scene.get_node("Modal/Bag")
			assert(bag.is_visible_in_tree())
			var slots = bag.get_node("Slots")
			assert(slots.columns == 8 and slots.get_child_count() == 24)
			var first = slots.get_child(0)
			assert(first.get_node("Icon").texture.region == Rect2(0, 0, 128, 128))
			var motion = InputEventMouseMotion.new()
			motion.position = first.get_global_rect().get_center()
			root.push_input(motion, true)
			await process_frame
			assert(bag.get_node("ItemName").text == ("Key" if "--skip" in OS.get_cmdline_user_args() else "Clé"))
			assert(first.get_theme_stylebox("panel").shadow_size > 0)
			await capture("inventory")
			motion.position = slots.get_child(1).get_global_rect().get_center()
			root.push_input(motion, true)
			assert(bag.get_node("ItemName").text.is_empty())
			assert(first.get_theme_stylebox("panel").shadow_size == 0)
			press_key(KEY_ESCAPE)
			assert(not bag.is_visible_in_tree())
		if step[1] == "Open":
			assert(scene.get_node("Modal/Bag").is_visible_in_tree())
			press_key(KEY_ESCAPE)
			click(yard, point, MOUSE_BUTTON_RIGHT)
			assert(wheel.is_visible_in_tree() and wheel.has_node("Close"))
			press_key(KEY_ESCAPE)
	await cross_gate(scene, yard, scene.get_node("Fence"), Vector2(1700, 700),
		"Fence" if "--skip" in OS.get_cmdline_user_args() else "Clôture")
	scene.get_node("Exterior").stop()
	scene.queue_free()
	await process_frame
	OS.delay_msec(100)
	print("OK yard")
	quit()

func check_mailbox(scene, yard):
	var wheel = scene.get_node("Modal/Wheel")
	var layer = yard.get_node("YardLayer")
	for step in [
		[Vector2(88, 610), "Open"],
		[Vector2(61, 630), "Raise"],
		[Vector2(95, 663), "Close"],
		[Vector2(64, 607), "Lower"],
		[Vector2(55, 618), "Open"],
		[Vector2(88, 630), "Close"]
	]:
		click(yard, layer.transform * step[0], MOUSE_BUTTON_RIGHT)
		if not wheel.is_visible_in_tree() or not wheel.has_node(step[1]):
			push_error("Missing mailbox action " + step[1])
			quit(1)
			return
		wheel.get_node(step[1]).pressed.emit()
		await create_timer(18 if step[0].y == 610 else 3).timeout
		await capture("mailbox_" + step[1])
	for check in [[Vector2(61, 630), "Raise"], [Vector2(88, 610), "Open"]]:
		click(yard, layer.transform * check[0], MOUSE_BUTTON_RIGHT)
		if not wheel.is_visible_in_tree() or not wheel.has_node(check[1]):
			push_error("Mailbox state did not reset after closing and lowering")
			quit(1)
			return
		press_key(KEY_ESCAPE)
	scene.get_node("Exterior").stop()
	scene.queue_free()
	await process_frame
	OS.delay_msec(100)
	print("OK mailbox and flag")
	quit()

func cross_gate(scene, source, destination, point, expected, second_after_arrival = false):
	var motion = InputEventMouseMotion.new()
	motion.position = point
	source.gui_input.emit(motion)
	var label = scene.get_node("Target")
	assert(label.visible and label.text == expected)
	click(source, point)
	if not second_after_arrival:
		click(source, point)
	if not destination.visible:
		await destination.visibility_changed
	await process_frame
	if second_after_arrival:
		var actor = destination.get_node("Party/wendy")
		var feet = actor.position
		click(destination, point, MOUSE_BUTTON_LEFT, true)
		await create_timer(0.2).timeout
		assert(actor.get_parent() == destination.get_node("Party") and actor.position == feet)
		assert(actor.get_child(0).get_node("AnimationPlayer").current_animation.begins_with("idle"))
	assert(destination.visible and not source.visible and not label.visible)
	check_active(scene, "Wendy")

func check_gate_translations(translation, english):
	var path = "res://localization/%s.csv" % ("en" if english else "fr")
	var csv = FileAccess.open(path, FileAccess.READ)
	assert(csv != null)
	var seen = {}
	while not csv.eof_reached():
		var row = csv.get_csv_line()
		if row.size() < 2 or not row[0].begins_with("opening."):
			continue
		assert(not seen.has(row[0]), "Duplicate key in %s: %s" % [path, row[0]])
		seen[row[0]] = row[1]
	for key in ["opening.exit", "opening.yard.back", "opening.fence.help", "opening.walk"]:
		assert(seen.has(key) and not seen[key].is_empty())
		assert(translation.get_message(key) == seen[key], "Reimport %s for %s" % [path, key])

func check_credit_skips(packed):
	Engine.time_scale = 6
	for phase in ["Video", "Credits", "Remake", "Title", "Subtitle"]:
		var scene = packed.instantiate()
		root.add_child(scene)
		var menu = scene.get_node("Selection")
		menu.get_node("Language").pressed.emit()
		menu.get_node("bernard").pressed.emit()
		menu.get_node("wendy").pressed.emit()
		menu.get_node("Start").pressed.emit()
		var intro = scene.get_node("Intro")
		var video = intro.get_node("Video")
		assert(intro.get_node("Credits/Heading").text == "Original Game")
		assert(intro.get_node("Remake/Developer").text == "Direction and development · Jaufré Devosse")
		await video.visibility_changed
		await process_frame
		if phase != "Video":
			video.finished.emit()
			if phase != "Credits":
				await intro.get_node(phase).visibility_changed
			await process_frame
		assert(intro.get_node(phase).is_visible_in_tree())
		assert(intro.get_node("ThemeMusic").playing == (phase != "Video"))
		assert(not scene.get_node("Exterior").playing)
		press_key(KEY_ESCAPE)
		video.finished.emit()
		intro.get_node("Skip").pressed.emit()
		await process_frame
		assert(scene.get_node("Fence").visible and scene.get_node("SkipBriefing").visible)
		assert(not intro.visible and not video.is_playing() and intro.get_node("StageTimer").is_stopped())
		assert(not intro.get_node("ThemeMusic").playing and scene.get_node("Exterior").playing)
		assert(scene.get_node("Fence/Party").get_child_count() == 3)
		assert(not intro.get_node("Subtitle").visible)
		scene.queue_free()
		await process_frame
	Engine.time_scale = 1
	print("OK original and remake credits, title and skip transitions")

func check_active(scene, active):
	click(scene, Vector2(900, 300), MOUSE_BUTTON_RIGHT)
	var wheel = scene.get_node("Modal/Wheel")
	wheel.get_node("Switch").pressed.emit()
	assert(wheel.is_visible_in_tree() and wheel.get_child_count() == 2)
	for id in ["Dave", "Michael", "Wendy"]:
		assert(wheel.has_node(id) == (active != id))
	press_key(KEY_ESCAPE)

func check_inventory_only(scene, target, point):
	var modal = scene.get_node("Modal")
	click(target, point, MOUSE_BUTTON_RIGHT)
	assert(modal.get_node("Wheel").get_child_count() == 3)
	modal.get_node("Wheel/Inventory").pressed.emit()
	assert(modal.get_node("Bag").is_visible_in_tree() and not modal.get_node("Wheel").visible)
	assert(not scene.get_node("Target").visible)
	press_key(KEY_ESCAPE)
	assert(not modal.visible)

func check_sign(scene, fence, party, english):
	var modal = scene.get_node("Modal")
	var wheel = modal.get_node("Wheel")
	var motion = InputEventMouseMotion.new()
	motion.position = Vector2(250, 560)
	fence.gui_input.emit(motion)
	assert(scene.get_node("Target").visible)
	assert(scene.get_node("Target").text == ("Sign" if english else "Panneau"))
	check_inventory_only(scene, fence, Vector2(890, 320))
	check_inventory_only(scene, scene, Vector2(5, 5))
	assert(not scene.has_node("Slot1") and not scene.has_node("DialogueSettings"))
	click(fence, motion.position)
	assert(not modal.visible)
	for slot in range(3):
		var actor = party.get_child(slot)
		var original = actor.position
		press_key(KEY_1 + slot)
		for repeat in range(2):
			click(fence, motion.position, MOUSE_BUTTON_RIGHT)
			assert(wheel.is_visible_in_tree() and wheel.get_child_count() == 4)
			for verb in ["Read", "Inventory", "Switch", "Options"]:
				assert(wheel.has_node(verb), verb)
			if not slot and not repeat:
				await capture("wheel")
			wheel.get_node("Read").pressed.emit()
			var speech = scene.get_node("Speech")
			assert(not modal.visible and speech.visible)
			assert(speech.text.begins_with(String(actor.name).capitalize()))
			assert(speech.text.contains("WARNING" if english else "ATTENTION"))
			click(fence, motion.position, MOUSE_BUTTON_RIGHT)
			wheel.get_node("Inventory").pressed.emit()
			var contents = modal.get_node("Bag/Contents")
			assert(contents.is_visible_in_tree() and not wheel.visible)
			assert(contents.text.contains(String(actor.name).capitalize()))
			var slots = modal.get_node("Bag/Slots")
			assert(slots.columns == 8 and slots.get_child_count() == 24)
			for cell in slots.get_children():
				assert(cell.get_node("Icon").texture == null)
			if repeat == 0:
				click(modal, Vector2(100, 900))
			else:
				press_key(KEY_ESCAPE)
			await process_frame
			assert(not modal.visible and actor.position == original and actor.get_parent() == party)

func check_briefings(packed):
	var friends = ["razor", "bernard", "wendy", "jeff", "michael", "syd"]
	var fr = load("res://localization/fr.text.translation")
	var pairs = []
	for i in range(friends.size()):
		for j in range(i + 1, friends.size()):
			pairs.append([friends[i], friends[j]])
	Engine.time_scale = 10
	for pair in pairs:
		var scene = packed.instantiate()
		root.add_child(scene)
		var menu = scene.get_node("Selection")
		for id in pair:
			menu.get_node(id).pressed.emit()
		menu.get_node("Start").pressed.emit()
		scene.get_node("Intro/Skip").pressed.emit()
		var expected = ["mansion", "sandy", "danger"]
		if "bernard" in pair:
			expected.append_array(["leaving", "recall", "okay"])
		for id in ["razor", "syd", "jeff", "michael"]:
			if id in pair:
				expected.append(id)
		expected.append("rescue")
		var speech = scene.get_node("Speech")
		var previous = ""
		while scene.get_node("SkipBriefing").visible:
			if speech.visible and speech.text != previous:
				previous = speech.text
				assert(not expected.is_empty())
				var line = expected.pop_front()
				var speaker = line if line in friends else ("bernard" if line in ["leaving", "okay"] else "dave")
				assert(previous.begins_with(fr.get_message("opening." + speaker)))
				assert(previous.ends_with(fr.get_message("opening.brief." + line)))
			await process_frame
		assert(expected.is_empty())
		scene.queue_free()
		await process_frame
	Engine.time_scale = 1
	print("OK briefing: 15 pairs")

func check_selection(menu, english):
	var friends = ["razor", "bernard", "wendy", "jeff", "michael", "syd"]
	var names = ["Dave", "Razor", "Bernard", "Wendy", "Jeff", "Michael", "Syd"]
	var ids = ["dave"] + friends
	var start = menu.get_node("Start")
	var dave = menu.get_node("dave")
	var biography = menu.get_node("Biography")
	var sound = menu.get_node("SelectionSound")
	var translation = load("res://localization/%s.text.translation" % ("en" if english else "fr"))
	check_gate_translations(translation, english)
	assert(sound.stream != null and sound.stream.get_length() > 0)
	assert(dave.disabled and dave.button_pressed)
	assert(start.disabled and start.text.ends_with("0 / 2"))
	dave.pressed.emit() # A forced event must not deselect Dave.
	assert(dave.button_pressed and start.text.ends_with("0 / 2"))
	for i in range(ids.size()):
		menu.get_node("Bio_" + ids[i]).pressed.emit()
		assert(biography.text.begins_with(names[i]))
		assert(biography.text == translation.get_message("opening.bio." + ids[i]))
		assert(menu.get_node("Bio_" + ids[i]).text == ("Biography" if english else "Biographie"))
		assert(start.disabled and start.text.ends_with("0 / 2"))
	for i in range(friends.size()):
		for j in range(i + 1, friends.size()):
			var first = menu.get_node(friends[i])
			var second = menu.get_node(friends[j])
			first.pressed.emit()
			assert(sound.playing)
			assert(start.disabled and start.text.ends_with("1 / 2"))
			first.pressed.emit() # Repeat the selection to remove it.
			assert(not first.button_pressed and start.text.ends_with("0 / 2"))
			first.pressed.emit()
			second.pressed.emit()
			assert(not start.disabled and start.text.ends_with("2 / 2"))
			assert(first.text.begins_with("2   ") and second.text.begins_with("3   "))
			for k in range(friends.size()):
				if k == i or k == j: continue
				var third = menu.get_node(friends[k])
				assert(third.disabled and not third.button_pressed)
				third.pressed.emit()
				assert(not third.button_pressed and start.text.ends_with("2 / 2"))
				# Every biography remains accessible even when its card is disabled.
				menu.get_node("Bio_" + friends[k]).pressed.emit()
				assert(biography.text == translation.get_message("opening.bio." + friends[k]))
			first.pressed.emit()
			assert(start.disabled and start.text.ends_with("1 / 2"))
			assert(second.text.begins_with("2   "))
			var replacement_index = (j + 1) % friends.size()
			if replacement_index == i:
				replacement_index = (replacement_index + 1) % friends.size()
			var replacement = menu.get_node(friends[replacement_index])
			assert(not replacement.disabled)
			replacement.pressed.emit()
			assert(not start.disabled and replacement.text.begins_with("3   "))
			replacement.pressed.emit()
			first.pressed.emit()
			assert(not start.disabled and first.text.begins_with("3   "))
			first.pressed.emit()
			second.pressed.emit()
			assert(start.disabled and start.text.ends_with("0 / 2"))
			assert(dave.disabled and dave.button_pressed)
	print("OK selection: 15 pairs, fixed Dave, bios, counter and replacement (%s)" % ("EN" if english else "FR"))
	return true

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

func check_menu(scene, english):
	var path = "user://opening-save.json"
	var user_dir = DirAccess.open("user://")
	if Array(user_dir.get_files()).any(func(file): return file.match("opening-save*.json")):
		push_error("Run the menu test in a clean user directory.")
		quit(1)
		return
	var yard = scene.get_node("Yard")
	var layer = yard.get_node("YardLayer")
	var wheel = scene.get_node("Modal/Wheel")
	click(scene, Vector2(900, 300), MOUSE_BUTTON_RIGHT)
	wheel.get_node("Options").pressed.emit()
	await process_frame
	var panel = scene.get_node("Options")
	assert(panel.is_visible_in_tree())
	var game = panel.find_child("Game", true, false)
	assert(game.is_visible_in_tree())
	assert(game.get_node("save").text == ("Save" if english else "Sauvegarder"))
	await capture("options")
	var quit_dialog = panel.get_node("QuitConfirmation")
	panel.find_child("quit", true, false).pressed.emit()
	await process_frame
	assert(quit_dialog.visible)
	await capture("quit_confirmation")
	quit_dialog.get_cancel_button().pressed.emit()
	await process_frame
	assert(not quit_dialog.visible and panel.is_visible_in_tree())
	panel.find_child("ai", true, false).button_pressed = true
	panel.find_child("ai", true, false).pressed.emit()
	await process_frame
	assert(not game.visible and panel.find_child("AI", true, false).is_visible_in_tree())
	await capture("settings")
	press_key(KEY_ESCAPE)
	await process_frame
	assert(not scene.get_node("Menu").visible)
	for step in [[Vector2(88, 610), "Open"], [Vector2(61, 630), "Raise"]]:
		click(yard, layer.transform * step[0], MOUSE_BUTTON_RIGHT)
		wheel.get_node(step[1]).pressed.emit()
		await create_timer(18 if step[1] == "Open" else 3).timeout
	for step in [[Vector2(754, 621), "Turn"], [Vector2(773, 619), "Take"]]:
		click(yard, layer.transform * step[0], MOUSE_BUTTON_RIGHT)
		wheel.get_node(step[1]).pressed.emit()
		await create_timer(16 if step[1] == "Turn" else 3).timeout
	click(scene, Vector2(900, 300), MOUSE_BUTTON_RIGHT)
	wheel.get_node("Switch").pressed.emit()
	await capture("portraits")
	wheel.get_node("Michael").pressed.emit()
	assert(scene.get_node("Fence").visible)
	check_active(scene, "Michael")
	var positions = {}
	for room in ["Fence", "Yard"]:
		for actor in scene.get_node(room + "/Party").get_children():
			positions[actor.get_path()] = actor.position
	assert(positions.size() == 3)
	press_key(KEY_F6)
	assert(scene.get_node("GameNotice").visible)
	press_key(KEY_F5)
	var created = Array(user_dir.get_files()).filter(func(file): return file.match("opening-save-*.json"))
	assert(created.size() == 1)
	# Simulate the single file used by previous versions.
	assert(user_dir.rename(created[0], "opening-save.json") == OK)
	assert(scene.get_node("GameNotice").text == ("Game saved" if english else "Partie sauvegardée"))
	await capture("saved")
	press_key(KEY_3)
	click(yard, layer.transform * Vector2(64, 607), MOUSE_BUTTON_RIGHT)
	wheel.get_node("Lower").pressed.emit()
	await create_timer(18).timeout
	click(yard, layer.transform * Vector2(61, 630), MOUSE_BUTTON_RIGHT)
	assert(wheel.has_node("Raise"))
	press_key(KEY_ESCAPE)
	press_key(KEY_F6)
	await process_frame
	await process_frame
	scene = root.get_node("Opening")
	var loaded = "Game loaded" if english else "Partie chargée"
	assert(scene.get_node("GameNotice").is_visible_in_tree() and scene.get_node("GameNotice").text == loaded)
	for actor in positions:
		assert(scene.get_node(actor).position.is_equal_approx(positions[actor]))
	check_active(scene, "Michael")
	press_key(KEY_3)
	yard = scene.get_node("Yard")
	layer = yard.get_node("YardLayer")
	wheel = scene.get_node("Modal/Wheel")
	for check in [[Vector2(64, 607), "Lower"], [Vector2(95, 663), "Close"]]:
		click(yard, layer.transform * check[0], MOUSE_BUTTON_RIGHT)
		assert(wheel.has_node(check[1]))
		press_key(KEY_ESCAPE)
	click(yard, layer.transform * Vector2(749, 533), MOUSE_BUTTON_RIGHT)
	assert(wheel.has_node("Unlock"))
	wheel.get_node("Inventory").pressed.emit()
	var icon = scene.get_node("Modal/Bag/Slots").get_child(0).get_node("Icon")
	assert(icon.is_visible_in_tree() and icon.texture.region == Rect2(0, 0, 128, 128))
	press_key(KEY_ESCAPE)
	press_key(KEY_ESCAPE)
	game = scene.get_node("Options").find_child("Game", true, false)
	game.get_node("save").pressed.emit()
	assert(scene.get_node("GameNotice").visible)
	game.get_node("new").pressed.emit()
	await process_frame
	await process_frame
	scene = root.get_node("Opening")
	assert(scene.get_node("Selection").visible)
	press_key(KEY_ESCAPE)
	game = scene.get_node("Options").find_child("Game", true, false)
	assert(game.get_node("save").disabled)
	game.get_node("load").pressed.emit()
	await process_frame
	var options = scene.get_node("Options")
	var rows = options.find_child("Rows", true, false)
	assert(rows.is_visible_in_tree() and rows.get_child_count() == 2)
	assert(options.find_child("back", true, false).text == ("Back" if english else "Retour"))
	var tooltip = rows.get_child(1).get_node("load").tooltip_text
	assert(ProjectSettings.globalize_path(path).simplify_path() in tooltip.replace("\\", "/"))
	var latest = rows.get_child(0)
	assert("Wendy" in latest.get_node("load").text)
	assert(("Garden" if english else "Jardin") in latest.get_node("load").tooltip_text)
	assert(latest.get_node("delete").icon != null)
	await process_frame
	await capture("saves")
	var confirmation = options.get_node("DeleteConfirmation")
	latest.get_node("delete").pressed.emit()
	assert(confirmation.visible)
	await process_frame
	await capture("delete_confirmation")
	confirmation.get_cancel_button().pressed.emit()
	await process_frame
	assert(rows.get_child_count() == 2 and not confirmation.visible)
	latest.get_node("delete").pressed.emit()
	confirmation.get_ok_button().pressed.emit()
	await process_frame
	assert(rows.get_child_count() == 1 and FileAccess.file_exists(path))
	assert("Michael" in rows.get_child(0).get_node("load").text)
	rows.get_child(0).get_node("load").pressed.emit()
	await process_frame
	await process_frame
	scene = root.get_node("Opening")
	assert(scene.get_node("GameNotice").is_visible_in_tree() and scene.get_node("GameNotice").text == loaded)
	assert(scene.has_node("Yard/Party/wendy"))
	check_active(scene, "Michael")
	press_key(KEY_3)
	yard = scene.get_node("Yard")
	layer = yard.get_node("YardLayer")
	click(yard, layer.transform * Vector2(749, 533), MOUSE_BUTTON_RIGHT)
	assert(scene.has_node("Modal/Wheel/Unlock"))
	press_key(KEY_ESCAPE)
	press_key(KEY_ESCAPE)
	options = scene.get_node("Options")
	game = options.find_child("Game", true, false)
	game.get_node("load").pressed.emit()
	rows = options.find_child("Rows", true, false)
	rows.get_child(0).get_node("delete").pressed.emit()
	options.get_node("DeleteConfirmation").get_ok_button().pressed.emit()
	await process_frame
	assert(not FileAccess.file_exists(path))
	assert(rows.get_child(0).text == ("No saved game available" if english else "Aucune sauvegarde disponible"))
	options.find_child("back", true, false).pressed.emit()
	assert(game.is_visible_in_tree() and options.find_child("quit", true, false).is_visible_in_tree())
	print("OK menu, F5/F6, legacy save, list, tooltip, cancel, delete, load, empty and back")
	scene.queue_free()
	await process_frame
	quit()

func check_narrative(scene, yard, layer, wheel, english):
	if not scene.has_method("ConfigureTestModel"):
		push_error("Build with tests/Dialogue.targets")
		quit(1)
		return
	scene.call("ConfigureTestModel", true)
	var search = "I'm looking for Sandy" if english else "Je cherche Sandy"
	var yes = "yes" if english else "oui"
	var steps = [[search, "friend"], [yes, "here"], ["yeah" if english else "ben oui", "proof"],
		[yes, "clarify"], [search, "friend"], [yes, "here"], ["no" if english else "non", "elsewhere"],
		["can I come in?" if english else "je peux entrer ?", "deny"],
		["where?" if english else "où ça", "whichPlace"],
		["where is the sign?" if english else "ou est le panneau ?", "signLocation"],
		["what does it say?" if english else "il dit quoi ?", "signText"],
		["yo", "salute"], ["hello" if english else "bonjour", "greeting"],
		["no, I have a package for you" if english else "non, j'ai un colis pour vous", "notInspection"],
		["It's in the mailbox" if english else "j'ai un colis pour vous. il est dans la boite aux lettres", "checkBox"],
		[yes, "checkAgain"],
		["is the mailbox open?" if english else "la boîte est ouverte ?", "boxClosed"],
		["what's behind the grate?" if english else "derrière le soupirail ?", "ventAsk"],
		["I hear scratching" if english else "j’entends un bruit", "ventWarning"],
		["just kidding!" if english else "je plaisante", "warning"]]
	for attempt in range(2):
		click(yard, layer.transform * Vector2(810, 500), MOUSE_BUTTON_RIGHT)
		wheel.get_node("Talk").pressed.emit()
		await create_timer(2).timeout
		var panel = scene.get_node("Dialogue")
		var field = panel.find_children("*", "LineEdit", true, false)[0]
		var send = panel.find_child("send", true, false)
		assert(field.is_visible_in_tree())
		if attempt == 0:
			field.text = search
			send.pressed.emit()
			press_key(KEY_ESCAPE)
			await process_frame
			assert(scene.call("LastIntent") == "")
			continue
		var history = panel.find_child("History", true, false)
		for step in steps:
			field.text = step[0]
			send.pressed.emit()
			var deadline = Time.get_ticks_msec() + 18000
			while not field.editable and Time.get_ticks_msec() < deadline:
				await process_frame
			var expected = {"clarify": ["clarify", "restate"], "deny": ["deny", "orders"]}.get(step[1], [step[1]])
			if not field.is_visible_in_tree() or not field.editable or scene.call("LastIntent") not in expected:
				push_error("Expected %s, got %s" % [step[1], scene.call("LastIntent")])
				quit(1)
				return
			if step[1] == "signText":
				assert(not history.get_parsed_text().to_lower().contains("inspection"))
			if step[1] == "checkBox":
				assert(history.get_parsed_text().contains("name on the label" if english else "mon nom sur l’étiquette"))
				await capture("delivery_dialogue")
		await capture("narrative")
		scene.call("DisconnectTestModel")
		field.text = search
		send.pressed.emit()
		var until = Time.get_ticks_msec() + 18000
		while field.is_visible_in_tree() and Time.get_ticks_msec() < until:
			await process_frame
		var choices = panel.find_child("Choices", true, false)
		assert(choices.is_visible_in_tree() and choices.get_item_metadata(0) == "polite")
		assert(scene.call("LastIntent") == "warning")
		var feet = yard.get_node("Party/wendy").position
		await select_line(choices, 1)
		await process_frame
		assert(not scene.has_node("Dialogue") and scene.get_node("Speech").visible)
		assert(scene.call("LastIntent") == "endVisit")
		assert(scene.get_node("Speech").text.contains("Dismissed" if english else "Rompez"))
		var ed = yard.get_node("Party/weird_ed")
		await scene.get_node("Speech").visibility_changed
		await process_frame
		assert(ed.get_child(0).get_node("AnimationPlayer").current_animation == "idle_back")
		await create_timer(4).timeout
		assert(not yard.has_node("Party/weird_ed") and yard.get_node("Party/wendy").position == feet)
	print("OK narrative, sign, cancellation, offline fallback, dismissal ", english)
	quit()

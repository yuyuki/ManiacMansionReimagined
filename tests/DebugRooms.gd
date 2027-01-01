extends SceneTree

var scene
var room
var wheel

func _initialize():
	run.call_deferred()

func click(point, right = false):
	var event = InputEventMouseButton.new()
	event.position = point
	event.button_index = MOUSE_BUTTON_RIGHT if right else MOUSE_BUTTON_LEFT
	event.pressed = true
	if right:
		event.position = room.get_global_transform_with_canvas() * point
		root.push_input(event, true)
		event.pressed = false
		root.push_input(event, true)
	else:
		room.gui_input.emit(event)

func capture(id):
	if "--capture" in OS.get_cmdline_user_args():
		await RenderingServer.frame_post_draw
		root.get_texture().get_image().save_png("user://debug_" + id + ".png")

func select_slot(labels):
	for slot in scene.get_node("Modal/Bag/Slots").get_children():
		if slot.accessibility_name in labels:
			var event = InputEventMouseButton.new()
			event.button_index = MOUSE_BUTTON_LEFT
			event.pressed = true
			slot.gui_input.emit(event)
			return
	assert(false, str(labels))

func equip_torch():
	for item in ["batteries", "flashlight"]:
		click(Vector2(800, 850), true)
		wheel.get_node("Chest").pressed.emit()
		scene.get_node("Modal/TestList").find_child(item, true, false).pressed.emit()
		await process_frame
		scene.get_node("Modal").hide()
	click(Vector2(800, 850), true)
	wheel.get_node("Inventory").pressed.emit()
	select_slot(["Lampe", "Flashlight"])
	wheel.get_node("Use").pressed.emit()
	select_slot(["Vieilles piles", "Old batteries"])
	click(Vector2(800, 850), true)
	wheel.get_node("Inventory").pressed.emit()
	select_slot(["Lampe", "Flashlight"])
	wheel.get_node("TurnOn").pressed.emit()
	await process_frame
	await process_frame

func check_insertion():
	var deadline = create_timer(12)
	var nearest = INF
	while deadline.time_left > 0:
		await process_frame
		var tape = room.get_node_or_null("HeldTape")
		if tape:
			nearest = min(nearest, tape.position.distance_to(Vector2(244, 562)))
		elif nearest < INF:
			break
	assert(nearest < 12, "Cassette missed tray: " + str(nearest))
	await create_timer(0.6).timeout

func run():
	create_timer(125).timeout.connect(func(): quit(1))
	scene = load("res://scenes/rooms/room_04.tscn").instantiate()
	root.add_child(scene)
	await process_frame
	room = scene.get_node("Dungeon")
	wheel = scene.get_node("Modal/Wheel")
	print(OS.get_user_data_dir())
	await capture("idle")
	var hover = scene.get_node("Target")
	var motion = InputEventMouseMotion.new()
	motion.position = Vector2(700, 548)
	room.gui_input.emit(motion)
	assert(hover.visible and hover.text in ["Brique descellée", "Loose brick"])
	motion.position = Vector2(780, 548)
	room.gui_input.emit(motion)
	assert(not hover.visible)
	click(Vector2(700, 548), true)
	assert(wheel.has_node("Push") and not wheel.has_node("Chest"))
	wheel.get_node("Options").pressed.emit()
	await process_frame
	var toggle = scene.find_child("TestMode", true, false)
	assert(toggle and not toggle.button_pressed)
	toggle.button_pressed = true
	await capture("options")
	scene.get_node("Options").ClosePanel()
	await process_frame
	if "--prison-key" in OS.get_cmdline_user_args():
		assert(await check_prison_key())
		scene.queue_free()
		await process_frame
		OS.delay_msec(150)
		quit(0)
		return
	click(Vector2(674, 692))
	await create_timer(1.05).timeout
	await capture("reach")
	await create_timer(1.45).timeout
	await capture("taken")
	click(Vector2(674, 692), true)
	assert(not wheel.has_node("Take"))
	wheel.get_node("Inventory").pressed.emit()
	assert(scene.get_node("Modal/Bag/Slots/Slot0").accessibility_name.contains("714"))
	scene.get_node("Modal").hide()
	click(Vector2(700, 548))
	await create_timer(1.35).timeout
	await capture("push")
	await create_timer(1).timeout
	await capture("open")
	click(Vector2(1300, 420), true)
	assert(wheel.has_node("Enter"), str(wheel.get_children()))
	wheel.get_node("Enter").pressed.emit()
	await create_timer(4).timeout
	assert(scene.has_node("Dungeon/Party/dave"))
	assert(room.get_node("Party/dave").position.distance_to(Vector2(1310, 650)) < 2)
	click(Vector2(1300, 420), true)
	assert(not wheel.has_node("Enter"))
	wheel.get_node("Chest").pressed.emit()
	var list = scene.get_node("Modal/TestList")
	await capture("chest")
	var items = list.find_children("*", "Button", true, false).filter(func(b): return b.icon != null)
	assert(items.size() == 24)
	var item_ids = items.map(func(b): return str(b.name))
	for id in ["tools", "cassette", "recordedTape", "otherTape"]:
		assert(item_ids.count(id) == 1, id)
	for button in items:
		assert(not button.text.is_empty(), button.name)
	list.find_child("glowing_key", true, false).pressed.emit()
	await process_frame
	assert(not scene.get_node("Modal/Bag/Slots/Slot1").accessibility_name.is_empty())
	scene.get_node("Modal").hide()
	click(Vector2(800, 850), true)
	wheel.get_node("Teleport").pressed.emit()
	list = scene.get_node("Modal/TestList")
	assert(list.find_children("Room*", "Button", true, false).size() == 40)
	await capture("rooms")
	for button in list.find_children("Room*", "Button", true, false):
		assert(button.text.length() > 5)
	list.find_child("Room02", true, false).pressed.emit()
	await process_frame
	var preview = scene.get_node("Room02")
	assert(preview.has_node("Bernard"))
	preview.find_children("*", "Button", true, false)[0].pressed.emit()
	await process_frame
	list = scene.get_node("Modal/TestList")
	list.find_child("Room03", true, false).pressed.emit()
	await process_frame
	assert(scene.has_node("Lounge/Party/dave"))
	room = scene.get_node("Lounge")
	click(Vector2(1470, 430))
	await create_timer(5).timeout
	room = scene.get_node("Library")
	assert(room.visible)
	await equip_torch()
	click(Vector2(495, 480), true)
	await process_frame
	wheel.get_node("Push").pressed.emit()
	await create_timer(4).timeout
	await capture("library")
	click(Vector2(495, 520))
	await create_timer(3).timeout
	click(Vector2(105, 425))
	await create_timer(5).timeout
	room = scene.get_node("Lounge")
	assert(room.visible)
	await capture("closed")
	var actor = room.get_node("Party/dave")
	var feet = Vector2(355, 730)
	assert(actor.position.distance_to(feet) > 800)
	click(Vector2(260, 530))
	var approach = create_timer(10)
	while actor.position.distance_to(feet) > 2 and approach.time_left > 0:
		await process_frame
	assert(actor.position.distance_to(feet) < 2)
	var arm = actor.get_child(0).get_node("Skeleton/Hip/Chest/ArmR/ForearmR")
	var start = arm.global_position
	await create_timer(0.4).timeout
	assert(arm.global_position.distance_to(start) > 5)
	await capture("reach")
	await create_timer(0.6).timeout
	await capture("tray")
	click(Vector2(260, 530), true)
	assert(wheel.has_node("Insert"))
	scene.get_node("Modal").hide()
	click(Vector2(800, 850), true)
	wheel.get_node("Inventory").pressed.emit()
	select_slot(["Cassette audio", "Audio cassette"])
	click(Vector2(260, 530))
	await check_insertion()
	click(Vector2(260, 530), true)
	assert(not wheel.has_node("ChangeTrack") and wheel.has_node("Take"))
	wheel.get_node("TurnOn").pressed.emit()
	await create_timer(1).timeout
	await create_timer(7).timeout
	for point in [Vector2(450, 335), Vector2(1035, 335), Vector2(765, 270)]:
		motion.position = point
		room.gui_input.emit(motion)
		assert(hover.visible, "Missing intact lounge prop at " + str(point))
	assert(not scene.get_node("CassetteOther").playing and not scene.get_node("CassetteCall").playing)
	click(Vector2(260, 530), true)
	assert(not wheel.has_node("ChangeTrack") and not wheel.has_node("Take"))
	scene.get_node("Modal").hide()
	click(Vector2(800, 850), true)
	wheel.get_node("Chest").pressed.emit()
	scene.get_node("Modal/TestList").find_child("recordedTape", true, false).pressed.emit()
	await process_frame
	scene.get_node("Modal").hide()
	click(Vector2(260, 530))
	await create_timer(1).timeout
	click(Vector2(260, 530))
	await check_insertion()
	click(Vector2(260, 530), true)
	wheel.get_node("TurnOn").pressed.emit()
	await create_timer(1).timeout
	assert(scene.get_node("CassetteCall").playing and not scene.get_node("CassetteOther").playing)
	await create_timer(7).timeout
	await capture("lounge")
	click(Vector2(260, 530))
	await create_timer(1).timeout
	click(Vector2(260, 530), true)
	wheel.get_node("Take").pressed.emit()
	await create_timer(1).timeout
	click(Vector2(260, 530), true)
	assert(wheel.has_node("Insert"))
	wheel.get_node("Insert").pressed.emit()
	await check_insertion()
	click(Vector2(755, 625), true)
	assert(wheel.has_node("Take"))
	scene.get_node("Modal").hide()
	for id in item_ids:
		click(Vector2(800, 850), true)
		wheel.get_node("Chest").pressed.emit()
		scene.get_node("Modal/TestList").find_child(id, true, false).pressed.emit()
		await process_frame
		assert(scene.get_node("Modal/Bag").is_visible_in_tree())
		scene.get_node("Modal").hide()
	print("OK grants: ", item_ids.size())
	assert(await check_cooperation())
	scene.queue_free()
	await process_frame
	OS.delay_msec(150)
	print("OK debug: badge, brick timer, chest, 40 destinations, preview return, cassette, chandelier and rusty key")
	quit(0)

func check_prison_key():
	click(Vector2(800, 850), true)
	wheel.get_node("Teleport").pressed.emit()
	scene.get_node("Modal/TestList").find_child("Room08", true, false).pressed.emit()
	await process_frame
	room = scene.get_node("Basement")
	var actor = room.get_node("Party/dave")
	click(Vector2(800, 850))
	await create_timer(4).timeout
	await capture("lock")
	click(Vector2(800, 850), true)
	wheel.get_node("Chest").pressed.emit()
	scene.get_node("Modal/TestList").find_child("rusty_key", true, false).pressed.emit()
	await process_frame
	var event = InputEventMouseButton.new()
	event.button_index = MOUSE_BUTTON_LEFT
	event.pressed = true
	scene.get_node("Modal/Bag/Slots/Slot0").gui_input.emit(event)
	var keyhole = Vector2(44, 386)
	click(keyhole)
	var start = actor.position
	await create_timer(0.5).timeout
	assert(actor.position.x < start.x and actor.position.x > 300)
	var approach = create_timer(6)
	while actor.position.distance_to(Vector2(170, 650)) > 2 and approach.time_left > 0:
		await process_frame
	assert(actor.position.distance_to(Vector2(170, 650)) < 2)
	await create_timer(0.4).timeout
	var arm = actor.get_child(0).get_node("Skeleton/Hip/Chest/ArmR/ForearmR")
	var grip = room.get_node("Party").to_local(arm.to_global(Vector2.DOWN * arm.get_length()))
	await capture("key")
	assert(grip.distance_to(keyhole) < 10, str(grip))
	await create_timer(0.32).timeout
	await capture("swing")
	await create_timer(0.55).timeout
	await capture("opened")
	click(Vector2(65, 390))
	var crossing = create_timer(2)
	var last_feet = actor.position
	while room.visible and crossing.time_left > 0:
		last_feet = actor.position
		if last_feet.x <= 145 and last_feet.x > 135:
			await capture("crossing")
		await process_frame
	assert(last_feet.x >= 125 and last_feet.x < 135 and last_feet.y < 618, str(last_feet))
	assert(actor.position.distance_to(Vector2(1310, 580)) < 10)
	await capture("threshold")
	room = scene.get_node("Dungeon")
	assert(room.visible and room.is_ancestor_of(actor))
	await create_timer(0.5).timeout
	assert(actor.position.y > 580 and actor.position.y < 720)
	await create_timer(2).timeout
	assert(actor.position.distance_to(Vector2(1310, 720)) < 2, str(actor.position))
	await capture("landing")
	click(Vector2(1300, 420))
	await create_timer(3).timeout
	assert(scene.has_node("Basement/Party/dave"))
	assert(actor.position.distance_to(Vector2(170, 650)) < 2)
	print("OK rusty key: approach, threshold, landing and return")
	return true

func switch_to(code):
	var key = InputEventKey.new()
	key.keycode = code
	key.pressed = true
	root.push_input(key)
	key.pressed = false
	root.push_input(key)

func teleport_to_cell():
	click(Vector2(800, 850), true)
	wheel.get_node("Teleport").pressed.emit()
	scene.get_node("Modal/TestList").find_child("Room04", true, false).pressed.emit()
	await process_frame
	room = scene.get_node("Dungeon")

func check_cooperation():
	await teleport_to_cell()
	click(Vector2(1290, 700))
	await create_timer(5).timeout
	switch_to(KEY_2)
	room = scene.get_node("Fence")
	await teleport_to_cell()
	click(Vector2(700, 548))
	var helper = room.get_node("Party/razor")
	while helper.position.distance_to(Vector2(623, 650)) > 2:
		await process_frame
	await create_timer(1).timeout
	switch_to(KEY_1)
	click(Vector2(1300, 420))
	await create_timer(2.5).timeout
	assert(scene.has_node("Basement/Party/dave"))
	assert(room.get_node("Party").get_child_count() == 1)
	print("OK brick: solo blocked, teammate escaped")
	room = scene.get_node("Basement")
	click(Vector2(1420, 410))
	await create_timer(0.5).timeout
	assert(room.visible and room.get_node("Party/dave").position.x > 150)
	var climber = room.get_node("Party/dave")
	while climber.position.y >= 535:
		await process_frame
	var start_scale = climber.scale.x
	await capture("stairs_bottom")
	await create_timer(2.4).timeout
	assert(room.visible and climber.position.y > 270 and climber.position.y < 380)
	assert(climber.scale.x < start_scale)
	await capture("stairs_middle")
	await create_timer(1.7).timeout
	assert(room.visible and climber.position.y < 250)
	await capture("stairs_top")
	await create_timer(1.5).timeout
	room = scene.get_node("Hall")
	assert(room.visible and room.get_node("Party/dave").position.distance_to(Vector2(1192, 699)) < 2)
	await capture("stairs")
	click(Vector2(1191, 455), true)
	assert(wheel.has_node("Open") and not wheel.has_node("Enter"))
	wheel.get_node("Open").pressed.emit()
	await create_timer(1).timeout
	assert(room.visible and scene.has_node("Hall/Party/dave"))
	print("OK stairs: ascent allowed, descent blocked without gargoyle")
	return true

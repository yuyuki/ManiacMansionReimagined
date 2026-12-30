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

func run():
	create_timer(60).timeout.connect(func(): quit(1))
	scene = load("res://scenes/rooms/room_04.tscn").instantiate()
	root.add_child(scene)
	await process_frame
	room = scene.get_node("Dungeon")
	wheel = scene.get_node("Modal/Wheel")
	print(OS.get_user_data_dir())
	await capture("idle")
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
	assert(items.size() == 21)
	var item_ids = items.map(func(b): return str(b.name))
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
	click(Vector2(280, 640))
	await create_timer(4).timeout
	click(Vector2(800, 850), true)
	wheel.get_node("Inventory").pressed.emit()
	var slot = scene.get_node("Modal/Bag/Slots/Slot0")
	assert(slot.accessibility_name.contains("assette"))
	var event = InputEventMouseButton.new()
	event.button_index = MOUSE_BUTTON_LEFT
	event.pressed = true
	slot.gui_input.emit(event)
	click(Vector2(260, 530))
	click(Vector2(260, 530), true)
	assert(wheel.has_node("ChangeTrack"))
	wheel.get_node("TurnOn").pressed.emit()
	await create_timer(7).timeout
	await capture("lounge")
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
	await create_timer(1).timeout
	assert(scene.has_node("Basement/Party/dave"))
	assert(room.get_node("Party").get_child_count() == 1)
	print("OK brick: solo blocked, teammate escaped")
	room = scene.get_node("Basement")
	click(Vector2(1420, 410))
	await create_timer(0.5).timeout
	assert(room.visible and room.get_node("Party/dave").position.x > 150)
	await create_timer(8).timeout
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

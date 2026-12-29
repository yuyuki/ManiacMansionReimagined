extends SceneTree

const KITCHEN_DOOR = Vector2(131, 330)
const DINING_DOOR = Vector2(1401, 330)
const FRIDGE = Vector2(1178, 547)
const CHEESE = Vector2(1149, 345)
const LETTUCE = Vector2(1224, 343)
const BOTTLES = Vector2(1151, 412)
const PEPSI = Vector2(1224, 412)
const ENVELOPE = Vector2(659, 449)
const MICROWAVE_ENVELOPE = Vector2(380, 309)
const MICROWAVE_JAR = Vector2(422, 310)
const CHAINSAW = Vector2(646, 325)
const WINDOW = Vector2(894, 367)
const BLOOD = Vector2(1284, 650)
const FLASHLIGHT = Vector2(270, 436)
const BATTERIES = Vector2(518, 441)
const STOVE = Vector2(393, 520)
const MICROWAVE = Vector2(455, 310)
const JAR = Vector2(1000, 420)
const FAUCET = Vector2(891, 433)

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
	var event = InputEventMouseButton.new()
	event.button_index = MOUSE_BUTTON_RIGHT if right else MOUSE_BUTTON_LEFT
	event.position = target.get_global_transform_with_canvas() * point
	event.pressed = true
	root.push_input(event, true)
	event.pressed = false
	root.push_input(event, true)

func click_global(point):
	var event = InputEventMouseButton.new()
	event.button_index = MOUSE_BUTTON_LEFT
	event.position = point
	event.pressed = true
	root.push_input(event, true)
	event.pressed = false
	root.push_input(event, true)

func action(room, point, verb):
	click(room, point, true)
	await process_frame
	var wheel = current_scene.get_node("Modal/Wheel")
	assert(wheel.is_visible_in_tree() and wheel.has_node(verb), room + "/" + verb)
	assert(not wheel.get_node(verb).tooltip_text.is_empty())
	if point == STOVE:
		assert(wheel.has_node("Open") and not wheel.has_node("Close"))
		assert(wheel.has_node("TurnOn") and not wheel.has_node("TurnOff"))
	if point == FRIDGE:
		assert(not wheel.has_node("Push") and not wheel.has_node("Pull"))
	wheel.get_node(verb).pressed.emit()
	await create_timer(6).timeout

func action_now(room, point, verb):
	click(room, point, true)
	await process_frame
	var wheel = current_scene.get_node("Modal/Wheel")
	assert(wheel.is_visible_in_tree() and wheel.has_node(verb), room + "/" + verb)
	wheel.get_node(verb).pressed.emit()
	await process_frame

func select_item(display_name):
	click("Kitchen", Vector2(800, 900), true)
	await process_frame
	var wheel = current_scene.get_node("Modal/Wheel")
	assert(wheel.has_node("Inventory"))
	wheel.get_node("Inventory").pressed.emit()
	await process_frame
	await pick_slot(display_name)

func pick_slot(display_name):
	assert(current_scene.get_node("Modal/Bag").is_visible_in_tree())
	var slots = current_scene.get_node("Modal/Bag/Slots")
	for slot in slots.get_children():
		if slot.accessibility_name == display_name:
			assert(slot.get_node("Icon").texture != null)
			click_global(slot.get_global_transform_with_canvas() * (slot.size / 2))
			await process_frame
			return
	assert(false, "Missing inventory item " + display_name)

func use_with(point, display_name):
	await action_now("Kitchen", point, "Use")
	var title = current_scene.get_node("Modal/Bag/Contents").text
	assert("Use " in title if "--en" in OS.get_cmdline_user_args() else "Avec quoi" in title)
	await pick_slot(display_name)
	assert(not current_scene.get_node("Modal").visible)
	await create_timer(6).timeout

func bag_action(item, verb):
	await select_item(item)
	var wheel = current_scene.get_node("Modal/Wheel")
	assert(wheel.visible and wheel.has_node(verb), item + "/" + verb)
	wheel.get_node(verb).pressed.emit()
	await process_frame

func check_profile(actor, right):
	var rig = actor.find_child("Skeleton", true, false).get_parent()
	assert(rig.get_node("Skeleton").is_visible_in_tree())
	assert((rig.scale.x > 0) == right)
	for name in ["Front", "Back", "WalkFront", "WalkBack"]:
		assert(not rig.get_node(name).is_visible_in_tree(), name)

func run():
	if not "kitchen-test-" in OS.get_user_data_dir():
		push_error("Use an isolated APPDATA directory named kitchen-test-<id>")
		quit(1)
		return
	change_scene_to_file("res://scenes/rooms/room_07.tscn")
	await scene_changed
	await process_frame
	assert(current_scene.get_node("Kitchen").visible)
	assert(current_scene.has_node("Kitchen/Party/dave"))

	# Cancel before walking, including when there are no objects.
	await action_now("Kitchen", MICROWAVE, "Use")
	assert(current_scene.get_node("Modal/Bag").is_visible_in_tree())
	var empty = current_scene.get_node("Modal/Bag/Contents").text
	assert("No items" in empty if "--en" in OS.get_cmdline_user_args() else "Aucun objet" in empty)
	key(KEY_ESCAPE)
	await process_frame
	assert(not current_scene.get_node("Modal").visible)

	# The stove remains closed and off after both refusals.
	for verb in ["TurnOn", "Open", "Use"]:
		await action("Kitchen", STOVE, verb)
		assert(not current_scene.get_node("Modal").visible)
		var stove_speech = current_scene.get_node("Speech").text
		assert(("micro-ondes" in stove_speech or "bonne idée" in stove_speech) if not ("--en" in OS.get_cmdline_user_args()) else ("microwave" in stove_speech or "good idea" in stove_speech))
	await action("Kitchen", Vector2(550, 350), "Take")
	var speech = current_scene.get_node("Speech").text
	assert(("collés" in speech) if not ("--en" in OS.get_cmdline_user_args()) else ("glued" in speech))
	await action("Kitchen", Vector2(550, 350), "Inspect")
	await action("Kitchen", WINDOW, "Inspect")
	await action("Kitchen", BLOOD, "Inspect")

	# Fridge open/close only; contents and pickups.
	await action("Kitchen", FRIDGE, "Inspect")
	await action("Kitchen", FRIDGE, "Open")
	await action("Kitchen", CHEESE, "Inspect")
	await action("Kitchen", CHEESE, "Take")
	await action("Kitchen", LETTUCE, "Inspect")
	await action("Kitchen", LETTUCE, "Take")
	await action("Kitchen", BOTTLES, "Inspect")
	await action("Kitchen", BOTTLES, "Take")
	await action("Kitchen", Vector2(1161, 482), "Inspect")
	assert("Yuck" in current_scene.get_node("Speech").text if "--en" in OS.get_cmdline_user_args() else "Beurk !" in current_scene.get_node("Speech").text)
	await action("Kitchen", PEPSI, "Read")
	assert("12" in current_scene.get_node("Speech").text and "354" in current_scene.get_node("Speech").text)
	await action("Kitchen", PEPSI, "Take")
	await select_item("Canette de Pepsi" if not ("--en" in OS.get_cmdline_user_args()) else "Can of Pepsi")
	await action("Kitchen", MICROWAVE, "Use")
	assert("micro-ondes" in current_scene.get_node("Speech").text if not ("--en" in OS.get_cmdline_user_args()) else "microwave" in current_scene.get_node("Speech").text)
	await action("Kitchen", FRIDGE, "Close")
	await action("Kitchen", FRIDGE, "Open")
	await action("Kitchen", FRIDGE, "Close")
	key(KEY_2)
	await process_frame
	assert(current_scene.has_node("Fence/Party/razor"))
	key(KEY_1)
	await process_frame
	assert(current_scene.has_node("Kitchen/Party/dave"))

	# The faucet requires a jar and converts it to C's "Jar of Water" item.
	await action("Kitchen", JAR, "Inspect")
	await action("Kitchen", JAR, "Take")
	await select_item("Bocal vide" if not ("--en" in OS.get_cmdline_user_args()) else "Empty jar")
	await action("Kitchen", FAUCET, "Use")
	speech = current_scene.get_node("Speech").text
	assert(("ouvrir le robinet" in speech) if not ("--en" in OS.get_cmdline_user_args()) else ("turn on the faucet" in speech.to_lower()))
	await action("Kitchen", FAUCET, "Open")
	await action_now("Kitchen", MICROWAVE, "Use")
	click_global(Vector2(32, 32))
	await process_frame
	assert(not current_scene.get_node("Modal").visible)
	await use_with(FAUCET, "Bocal vide" if not ("--en" in OS.get_cmdline_user_args()) else "Empty jar")
	assert("rempli" in current_scene.get_node("Speech").text if not ("--en" in OS.get_cmdline_user_args()) else "filled" in current_scene.get_node("Speech").text)
	await action("Kitchen", FAUCET, "Close")
	await action("Kitchen", FAUCET, "Inspect")

	# Flashlight refusal without batteries, then successful installation and switch.
	await action("Kitchen", FLASHLIGHT, "Take")
	await bag_action("Lampe" if not ("--en" in OS.get_cmdline_user_args()) else "Flashlight", "TurnOn")
	speech = current_scene.get_node("Speech").text
	assert(("piles" in speech) if not ("--en" in OS.get_cmdline_user_args()) else ("batteries" in speech))
	await action("Kitchen", BATTERIES, "Take")
	await bag_action("Lampe" if not ("--en" in OS.get_cmdline_user_args()) else "Flashlight", "Use")
	await pick_slot("Vieilles piles" if not ("--en" in OS.get_cmdline_user_args()) else "Old batteries")
	assert(not current_scene.get_node("Modal").visible)
	await bag_action("Lampe" if not ("--en" in OS.get_cmdline_user_args()) else "Flashlight", "TurnOn")
	await bag_action("Lampe" if not ("--en" in OS.get_cmdline_user_args()) else "Flashlight", "TurnOff")

	# The chainsaw can be picked up but both C activation verbs refuse without fuel.
	await action("Kitchen", CHAINSAW, "Take")
	await bag_action("Tronçonneuse" if not ("--en" in OS.get_cmdline_user_args()) else "Chainsaw", "Inspect")
	await bag_action("Tronçonneuse" if not ("--en" in OS.get_cmdline_user_args()) else "Chainsaw", "TurnOn")
	await bag_action("Tronçonneuse" if not ("--en" in OS.get_cmdline_user_args()) else "Chainsaw", "Use")
	assert(not current_scene.get_node("Modal").visible)
	await use_with(MICROWAVE, "Tronçonneuse" if not ("--en" in OS.get_cmdline_user_args()) else "Chainsaw")
	await action("Kitchen", ENVELOPE, "Inspect")
	await action("Kitchen", ENVELOPE, "Open")

	# Empty microwave and closed-door item placement refusals.
	await action("Kitchen", MICROWAVE, "TurnOn")
	speech = current_scene.get_node("Speech").text
	assert(("vide" in speech) if not ("--en" in OS.get_cmdline_user_args()) else ("empty microwave" in speech))
	await select_item("Bocal d’eau" if not ("--en" in OS.get_cmdline_user_args()) else "Jar of Water")
	await action("Kitchen", MICROWAVE, "Use")
	speech = current_scene.get_node("Speech").text
	assert(("ouvrir le micro-ondes" in speech) if not ("--en" in OS.get_cmdline_user_args()) else ("open the microwave" in speech.to_lower()))

	# C combo: envelope and water jar go in only while open; envelope alone cannot run.
	await action("Kitchen", MICROWAVE, "Open")
	await use_with(MICROWAVE, "Enveloppe" if not ("--en" in OS.get_cmdline_user_args()) else "Envelope")
	await action("Kitchen", MICROWAVE, "Close")
	await action("Kitchen", MICROWAVE, "TurnOn")
	speech = current_scene.get_node("Speech").text
	assert(("liquide" in speech) if not ("--en" in OS.get_cmdline_user_args()) else ("liquid" in speech))
	await action("Kitchen", MICROWAVE, "Open")
	await action("Kitchen", MICROWAVE_ENVELOPE, "Open")
	await action("Kitchen", MICROWAVE, "Close")
	await action("Kitchen", MICROWAVE, "Open")
	await select_item("Bocal d’eau" if not ("--en" in OS.get_cmdline_user_args()) else "Jar of Water")
	await action("Kitchen", MICROWAVE, "Use")
	await action("Kitchen", MICROWAVE, "Close")
	await action_now("Kitchen", MICROWAVE, "TurnOn")
	await action_now("Kitchen", MICROWAVE, "TurnOff")
	await action("Kitchen", MICROWAVE, "Open")
	await action("Kitchen", MICROWAVE_JAR, "Take")
	await action("Kitchen", MICROWAVE, "Close")
	await action("Kitchen", MICROWAVE, "Open")
	await select_item("Bocal d’eau" if not ("--en" in OS.get_cmdline_user_args()) else "Jar of Water")
	await action("Kitchen", MICROWAVE, "Use")
	await select_item("Enveloppe" if not ("--en" in OS.get_cmdline_user_args()) else "Envelope")
	await action("Kitchen", MICROWAVE, "Use")
	await action("Kitchen", MICROWAVE, "Close")
	await action("Kitchen", MICROWAVE, "TurnOn")
	await action("Kitchen", MICROWAVE, "Open")
	await action("Kitchen", MICROWAVE_ENVELOPE, "Inspect")
	assert("timbre" in current_scene.get_node("Speech").text if not ("--en" in OS.get_cmdline_user_args()) else "stamp" in current_scene.get_node("Speech").text)
	await action("Kitchen", MICROWAVE_ENVELOPE, "Open")
	await action("Kitchen", MICROWAVE_JAR, "Take")
	speech = current_scene.get_node("Speech").text
	assert(("encore trop chaud" in speech) if not ("--en" in OS.get_cmdline_user_args()) else ("too hot" in speech))
	await create_timer(61).timeout
	await action("Kitchen", MICROWAVE_JAR, "Take")
	assert(current_scene.get_node("Kitchen").visible)

	# Dining door changes state and offers no passage to room 37.
	await action("Kitchen", DINING_DOOR, "Open")
	click("Kitchen", DINING_DOOR, true)
	await process_frame
	assert(not current_scene.get_node("Modal/Wheel").has_node("Enter"))
	current_scene.get_node("Modal").hide()
	await action("Kitchen", DINING_DOOR, "Close")

	# Hall door blocks a return when closed and preserves the room state on re-entry.
	click("Kitchen", KITCHEN_DOOR, true)
	await process_frame
	var open_door_wheel = current_scene.get_node("Modal/Wheel")
	assert(open_door_wheel.has_node("Enter") and open_door_wheel.has_node("Close") and open_door_wheel.has_node("Inspect"))
	current_scene.get_node("Modal").hide()
	await action("Kitchen", KITCHEN_DOOR, "Close")
	click("Kitchen", KITCHEN_DOOR, true)
	await process_frame
	assert(not current_scene.get_node("Modal/Wheel").has_node("Enter"))
	assert(current_scene.get_node("Modal/Wheel").has_node("Open"))
	assert(current_scene.get_node("Modal/Wheel").has_node("Inspect"))
	current_scene.get_node("Modal").hide()
	await action("Kitchen", KITCHEN_DOOR, "Open")
	await action("Kitchen", KITCHEN_DOOR, "Enter")
	assert(current_scene.has_node("Hall/Party/dave"))
	await action("Hall", Vector2(479, 433), "Close")
	await action("Hall", Vector2(479, 433), "Open")
	await action("Hall", Vector2(479, 433), "Enter")
	assert(current_scene.has_node("Kitchen/Party/dave"))
	await action("Kitchen", KITCHEN_DOOR, "Close")
	click("Kitchen", KITCHEN_DOOR, true)
	await process_frame
	assert(current_scene.get_node("Modal/Wheel").has_node("Open"))
	assert(not current_scene.get_node("Modal/Wheel").has_node("Enter"))
	current_scene.get_node("Modal").hide()
	await action("Kitchen", KITCHEN_DOOR, "Open")
	await action("Kitchen", KITCHEN_DOOR, "Enter")
	assert(current_scene.has_node("Hall/Party/dave"))
	await action("Hall", Vector2(479, 433), "Enter")
	assert(current_scene.has_node("Kitchen/Party/dave"))

	# Left-click opens and crosses, even from a closed door.
	await action("Kitchen", KITCHEN_DOOR, "Close")
	click("Kitchen", KITCHEN_DOOR)
	var actor = current_scene.get_node("Kitchen/Party/dave")
	var saw_exit = false
	for frame in range(240):
		await process_frame
		if not current_scene.get_node("Kitchen").visible:
			break
		if actor.position.x < 202:
			check_profile(actor, false)
			saw_exit = true
	assert(saw_exit)
	await create_timer(1).timeout
	assert(current_scene.has_node("Hall/Party/dave"))
	await action("Hall", Vector2(479, 433), "Close")
	click("Hall", Vector2(479, 433))
	var saw_entry = false
	for frame in range(240):
		await process_frame
		if current_scene.get_node("Kitchen").visible:
			check_profile(actor, true)
			assert(is_equal_approx(actor.position.y, 661.0))
			if actor.position.x >= 207:
				break
			saw_entry = true
	assert(saw_entry and actor.position.is_equal_approx(Vector2(207, 661)))
	await create_timer(0.5).timeout
	check_profile(actor, true)
	assert(current_scene.has_node("Kitchen/Party/dave"))
	key(KEY_F5)
	var files = DirAccess.get_files_at("user://")
	var saves = Array(files).filter(func(file): return file.begins_with("opening-save-") and file.ends_with(".json"))
	assert(saves.size() == 1, "Use a fresh test directory")
	var raw = JSON.parse_string(FileAccess.get_file_as_string("user://" + saves[0]))
	assert(raw.Kitchen.Bags[0].has("pepsi") and not raw.Kitchen.Available.has("cheese") and not raw.Kitchen.Available.has("waterJar"))
	assert(raw.Kitchen.Bags[0].has("cheese") and raw.Kitchen.Bags[0].has("lettuce") and raw.Kitchen.Bags[0].has("bottles"))
	assert(raw.Kitchen.Bags[0].has("waterJar") and raw.Kitchen.Bags[0].has("envelope") and raw.Kitchen.Bags[1].is_empty())
	assert(raw.Kitchen.JarFilled and raw.Kitchen.EnvelopeHeated)
	assert(raw.Hall.Kitchen and raw.Kitchen.FlashlightPowered and not raw.Kitchen.FlashlightOn)
	for item in ["flashlight", "chainsaw"]:
		assert(raw.Kitchen.Bags[0].has(item) and not raw.Kitchen.Available.has(item))
	assert(not raw.Kitchen.Bags[0].has("batteries"))
	assert(not "hamster" in JSON.stringify(raw).to_lower())
	var previous = current_scene
	key(KEY_F6)
	await create_timer(1).timeout
	assert(not is_instance_valid(previous) and current_scene.has_node("Kitchen/Party/dave"))
	await select_item("Bocal d’eau" if not ("--en" in OS.get_cmdline_user_args()) else "Jar of Water")
	current_scene.get_node("Modal").hide()
	click("Kitchen", KITCHEN_DOOR, true)
	await process_frame
	assert(current_scene.get_node("Modal/Wheel").has_node("Enter"))
	current_scene.get_node("Modal").hide()
	click("Kitchen", STOVE, true)
	await process_frame
	assert(current_scene.get_node("Modal/Wheel").has_node("TurnOn"))
	assert(not current_scene.get_node("Modal/Wheel").has_node("TurnOff"))
	assert(not current_scene.get_node("Modal/Wheel").has_node("Close"))
	print("OK kitchen ", "EN" if "--en" in OS.get_cmdline_user_args() else "FR")
	quit()

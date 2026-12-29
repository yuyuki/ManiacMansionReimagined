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
	if room == "Yard":
		point = target.get_node("YardLayer").transform * point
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

func check_visit(missing):
	var entered = false
	var reacted = false
	var reached_fridge = false
	for frame in range(6000):
		await process_frame
		if current_scene.has_node("Kitchen/Party/weird_ed"):
			entered = true
			reached_fridge = reached_fridge or current_scene.get_node("Kitchen/Party/weird_ed").position.x > 900
			var line = current_scene.get_node("Speech").text
			reacted = reacted or (("Where" in line or "Où" in line) if missing else "hamster" in line)
		elif entered:
			break
	assert(entered and reached_fridge and reacted and not current_scene.has_node("Kitchen/Party/weird_ed"))
	print("OK Ed cheese missing=", missing)

func test_extras():
	await action("Kitchen", FRIDGE, "Open")
	await action("Kitchen", KITCHEN_DOOR, "Enter")
	await create_timer(14).timeout
	key(KEY_F5)
	await process_frame
	var previous = current_scene
	key(KEY_F6)
	await create_timer(1).timeout
	assert(not is_instance_valid(previous))
	key(KEY_3)
	await process_frame
	assert(current_scene.get_node("Fence").visible)
	await check_visit(false)
	assert(current_scene.get_node("Fence").visible)
	key(KEY_1)
	await process_frame
	click("Hall", Vector2(479, 433))
	await create_timer(5).timeout
	await action("Kitchen", FRIDGE, "Open")
	click("Kitchen", CHEESE, true)
	await process_frame
	assert(not current_scene.get_node("Modal/Wheel").has_node("Take"))
	key(KEY_ESCAPE)
	await process_frame
	await action("Kitchen", FLASHLIGHT, "Take")
	await action("Kitchen", BATTERIES, "Take")
	var lamp = "Flashlight" if "--en" in OS.get_cmdline_user_args() else "Lampe"
	await bag_action(lamp, "Use")
	await pick_slot("Old batteries" if "--en" in OS.get_cmdline_user_args() else "Vieilles piles")
	await bag_action(lamp, "TurnOn")
	await create_timer(61).timeout
	await bag_action(lamp, "TurnOn")
	key(KEY_F5)
	await process_frame
	var files = Array(DirAccess.get_files_at("user://")).filter(func(f): return f.begins_with("opening-save-"))
	assert(files.size() == 2)
	var raw
	for file in files:
		var data = JSON.parse_string(FileAccess.get_file_as_string("user://" + file))
		if data.Kitchen.CheeseDelay == -1:
			raw = data
		else:
			assert(data.Kitchen.CheeseDelay > 30 and data.Kitchen.CheeseDelay < 43)
	assert(raw != null)
	assert(raw.Kitchen.BatterySeconds == 0 and not raw.Kitchen.FlashlightOn)
	assert(not raw.Kitchen.EnvelopeOpened and not raw.Kitchen.Bags[0].has("quarter"))
	assert(not raw.Kitchen.Available.has("cheese") and not raw.Kitchen.Available.has("hamster"))
	print("OK kitchen extras")
	quit()

# Only this isolated save simulates pickups from rooms 36 and 09.
func load_puzzle_items():
	key(KEY_F5)
	await process_frame
	var files = Array(DirAccess.get_files_at("user://")).filter(func(f): return f.begins_with("opening-save-"))
	assert(files.size() == 1)
	var path = "user://" + files[0]
	var source = FileAccess.get_file_as_string(path)
	var raw = JSON.parse_string(source)
	for item in ["jar", "hamster", "envelope"]:
		assert(not raw.Kitchen.Available.has(item))
		assert(not raw.Kitchen.Bags[0].has(item))
	raw.Kitchen.Available.append("hamster") # legacy countertop
	raw.Kitchen.Bags[0].append_array(["jar", "envelope"])
	var file = FileAccess.open(path, FileAccess.WRITE)
	# Preserve integer types in the rest of the .NET save.
	var start = source.rfind('"Available":[')
	var end = source.find(',"EnvelopeInMicrowave":', start)
	assert(start > 0 and end > start)
	file.store_string(source.left(start) + '"Available":' + JSON.stringify(raw.Kitchen.Available)
		+ ',"Bags":' + JSON.stringify(raw.Kitchen.Bags) + source.substr(end))
	file.close()
	var previous = current_scene
	key(KEY_F6)
	await create_timer(1).timeout
	assert(not is_instance_valid(previous))

func test_encounters():
	await create_timer(1).timeout
	click("Kitchen", FRIDGE, true)
	await process_frame
	assert(current_scene.has_node("Modal/Wheel/Close"))
	key(KEY_ESCAPE)
	await process_frame
	click("Kitchen", Vector2(800, 815))
	await create_timer(9).timeout
	assert(current_scene.has_node("Dungeon/Party/dave"))
	assert(not current_scene.has_node("Kitchen/Party/nurse_edna"))
	key(KEY_F5)
	await process_frame
	key(KEY_2)
	await process_frame
	assert(current_scene.get_node("Fence").visible)
	await create_timer(2).timeout
	key(KEY_F6)
	await create_timer(1).timeout
	assert(current_scene.has_node("Dungeon/Party/dave") and current_scene.get_node("Dungeon").visible)
	assert(not current_scene.has_node("Kitchen/Party/nurse_edna"))
	click("Dungeon", Vector2(960, 820))
	await create_timer(4).timeout
	assert(current_scene.get_node("Dungeon/Party/dave").position.x > 900)
	current_scene.queue_free()
	await process_frame
	OS.delay_msec(150) # Allow exterior audio playback to release after the switch.
	print("OK Edna capture, switch, restore, dungeon walk")
	quit()

func test_escape():
	click("Kitchen", Vector2(800, 740))
	for frame in range(600):
		await process_frame
		if current_scene.get_node("Speech").visible: break
	assert(current_scene.get_node("Speech").visible)
	click("Kitchen", KITCHEN_DOOR)
	await create_timer(6).timeout
	assert(current_scene.has_node("Hall/Party/dave"))
	assert(not current_scene.has_node("Kitchen/Party/nurse_edna"))
	click("Hall", Vector2(479, 433))
	await create_timer(5).timeout
	await action("Kitchen", FRIDGE, "Open")
	await create_timer(77).timeout
	assert(current_scene.has_node("Dungeon/Party/dave"))
	assert(not current_scene.has_node("Kitchen/Party/weird_ed"))
	key(KEY_F5)
	await process_frame
	var files = Array(DirAccess.get_files_at("user://")).filter(func(f): return f.begins_with("opening-save-"))
	var raw = JSON.parse_string(FileAccess.get_file_as_string("user://" + files[0]))
	assert(raw.Kitchen.Available.has("cheese") and raw.Kitchen.CheeseDelay == -1)
	print("OK escape Edna, Ed capture interrupts cheese")
	quit()

func test_evade_ed():
	await create_timer(20).timeout
	key(KEY_F5)
	await process_frame
	key(KEY_F6)
	await create_timer(1).timeout
	assert(current_scene.has_node("Kitchen/Party/nurse_edna"))
	await create_timer(280).timeout
	assert(not current_scene.has_node("Kitchen/Party/nurse_edna"))
	await action("Kitchen", FRIDGE, "Open")
	click("Kitchen", Vector2(260, 730))
	for frame in range(5000):
		await process_frame
		if current_scene.has_node("Kitchen/Party/weird_ed"): break
	assert(current_scene.has_node("Kitchen/Party/weird_ed"))
	click("Kitchen", KITCHEN_DOOR)
	await create_timer(6).timeout
	assert(current_scene.has_node("Hall/Party/dave"))
	assert(not current_scene.has_node("Kitchen/Party/weird_ed"))
	print("OK Edna timer restored, Ed evaded")
	quit()

func test_ally():
	await action("Kitchen", KITCHEN_DOOR, "Enter")
	await action("Hall", Vector2(837, 380), "Climb")
	await create_timer(302).timeout
	await action("Hall", Vector2(102, 488), "Leave")
	for frame in range(500):
		await process_frame
		if current_scene.get_node("EdInterior").visible:
			key(KEY_ESCAPE)
			await process_frame
			break
	await action("Yard", Vector2(112, 700), "Take")
	for frame in range(4000):
		await process_frame
		if current_scene.has_node("Yard/Party/weird_ed"): break
	await create_timer(5).timeout
	await action("Yard", Vector2(810, 500), "Give")
	await create_timer(14).timeout
	assert(not current_scene.has_node("Yard/Party/weird_ed"))
	key(KEY_F5)
	await process_frame
	var files = Array(DirAccess.get_files_at("user://")).filter(func(f): return f.begins_with("opening-save-"))
	var raw = JSON.parse_string(FileAccess.get_file_as_string("user://" + files[0]))
	assert(raw.Yard.Mail.EdFriendly and raw.Yard.Mail.ParcelOwner == -1)
	key(KEY_F6)
	await create_timer(1).timeout
	# Object 386 still rings, but an ally does not start a new trip.
	await action("Yard", Vector2(919, 536), "Ring")
	for frame in range(420):
		await process_frame
		assert(not current_scene.get_node("EdInterior").visible)
	assert(not current_scene.has_node("Yard/Party/weird_ed"))
	await action("Yard", Vector2(749, 533), "Enter")
	click("Hall", Vector2(479, 433))
	await create_timer(6).timeout
	await action("Kitchen", FRIDGE, "Open")
	for frame in range(5000):
		await process_frame
		if current_scene.has_node("Kitchen/Party/weird_ed"): break
	assert("raid" in current_scene.get_node("Speech").text)
	await check_visit(false)
	assert(current_scene.has_node("Kitchen/Party/dave"))
	current_scene.queue_free()
	await process_frame
	OS.delay_msec(150)
	print("OK delivery, give parcel, ally restored and greeted")
	quit()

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

	assert(current_scene.has_node("Kitchen/Party/nurse_edna"))
	if "--evade" in OS.get_cmdline_user_args():
		await test_evade_ed()
		return
	if "--ally" in OS.get_cmdline_user_args():
		await test_ally()
		return
	if "--encounters" in OS.get_cmdline_user_args():
		await test_encounters()
		return
	if "--escape" in OS.get_cmdline_user_args():
		await test_escape()
		return
	await create_timer(301).timeout
	assert(not current_scene.has_node("Kitchen/Party/nurse_edna"))

	# Cancel before walking, including when there are no objects.
	await action_now("Kitchen", MICROWAVE, "Use")
	assert(current_scene.get_node("Modal/Bag").is_visible_in_tree())
	var empty = current_scene.get_node("Modal/Bag/Contents").text
	assert("No items" in empty if "--en" in OS.get_cmdline_user_args() else "Aucun objet" in empty)
	key(KEY_ESCAPE)
	await process_frame
	assert(not current_scene.get_node("Modal").visible)

	if "--cold" in OS.get_cmdline_user_args():
		await load_puzzle_items()
		var english = "--en" in OS.get_cmdline_user_args()
		await bag_action("Envelope" if english else "Enveloppe", "Open")
		assert("quarter" in current_scene.get_node("Speech").text if english else "25" in current_scene.get_node("Speech").text)
		var torn = "Ripped envelope" if english else "Enveloppe déchirée"
		await bag_action(torn, "Open")
		await action("Kitchen", MICROWAVE, "Open")
		await use_with(MICROWAVE, torn)
		assert("unusable" in current_scene.get_node("Speech").text if english else "inutilisable" in current_scene.get_node("Speech").text)
		key(KEY_F5)
		await process_frame
		var found = false
		for file in DirAccess.get_files_at("user://"):
			if not file.begins_with("opening-save-"): continue
			var state = JSON.parse_string(FileAccess.get_file_as_string("user://" + file)).Kitchen
			if state.EnvelopeOpened:
				assert(not state.EnvelopeHeated and state.Bags[0].count("quarter") == 1)
				found = true
		assert(found)
		key(KEY_F6)
		await create_timer(1).timeout
		await bag_action(torn, "Open")
		print("OK cold envelope")
		quit()
		return

	if "--extras" in OS.get_cmdline_user_args():
		await test_extras()
		return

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
	await action("Kitchen", KITCHEN_DOOR, "Enter")
	await check_visit(true)
	click("Hall", Vector2(479, 433))
	await create_timer(5).timeout
	await action("Kitchen", FRIDGE, "Open")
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
	await load_puzzle_items()
	for point in [JAR, ENVELOPE, Vector2(756, 428)]:
		click("Kitchen", point, true)
		await process_frame
		var wheel = current_scene.get_node("Modal/Wheel")
		assert(not wheel.has_node("Take") and not wheel.has_node("Open"))
		key(KEY_ESCAPE)
		await process_frame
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
	await action("Kitchen", MICROWAVE_ENVELOPE, "Take")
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
	await bag_action("Enveloppe" if not ("--en" in OS.get_cmdline_user_args()) else "Envelope", "Use")
	await action("Kitchen", MICROWAVE, "Use")
	await action("Kitchen", MICROWAVE, "Close")
	await action("Kitchen", MICROWAVE, "TurnOn")
	await action("Kitchen", MICROWAVE, "Open")
	await action("Kitchen", MICROWAVE_ENVELOPE, "Inspect")
	assert("colle" in current_scene.get_node("Speech").text if not ("--en" in OS.get_cmdline_user_args()) else "glue" in current_scene.get_node("Speech").text)
	await action("Kitchen", MICROWAVE_ENVELOPE, "Take")
	await bag_action("Envelope" if "--en" in OS.get_cmdline_user_args() else "Enveloppe", "Open")
	assert("intact" in current_scene.get_node("Speech").text)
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

	# Returning from the hall reopened the shared door.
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
	assert(saves.size() == 2, "Use a fresh test directory")
	var raw
	for filename in saves:
		var data = JSON.parse_string(FileAccess.get_file_as_string("user://" + filename))
		if data.Kitchen.EnvelopeHeated:
			raw = data
	assert(raw != null and raw.Kitchen.EnvelopeOpened and raw.Kitchen.Bags[0].count("quarter") == 1)
	assert(raw.Kitchen.Bags[0].has("pepsi") and not raw.Kitchen.Available.has("cheese") and not raw.Kitchen.Available.has("waterJar"))
	assert(raw.Kitchen.Bags[0].has("cheese") and raw.Kitchen.Bags[0].has("lettuce") and raw.Kitchen.Bags[0].has("bottles"))
	assert(raw.Kitchen.Bags[0].has("waterJar") and raw.Kitchen.Bags[0].has("envelope") and raw.Kitchen.Bags[1].is_empty())
	assert(raw.Kitchen.JarFilled and raw.Kitchen.EnvelopeHeated)
	assert(raw.Hall.Kitchen and raw.Kitchen.FlashlightPowered and not raw.Kitchen.FlashlightOn)
	for item in ["flashlight", "chainsaw"]:
		assert(raw.Kitchen.Bags[0].has(item) and not raw.Kitchen.Available.has(item))
	assert(not raw.Kitchen.Bags[0].has("batteries"))
	assert(not raw.Kitchen.Available.has("hamster") and raw.Kitchen.CheeseDelay == -1)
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

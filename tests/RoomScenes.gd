extends SceneTree

func _initialize():
	run.call_deferred()

func run():
	var count := 0
	for file in DirAccess.get_files_at("res://assets/rooms"):
		if not (file.begins_with("room_") and file.ends_with(".png")):
			continue
		var path := "res://scenes/rooms/" + file.get_basename() + ".tscn"
		if change_scene_to_file(path) != OK:
			quit(1)
			return
		await scene_changed
		await process_frame
		var scene := current_scene
		var valid: bool
		if file in ["room_03.png", "room_04.png", "room_05.png", "room_07.png", "room_08.png"]:
			var location = {"room_03.png": "Lounge", "room_05.png": "Library", "room_04.png": "Dungeon",
				"room_07.png": "Kitchen", "room_08.png": "Basement"}[file]
			var room = scene.get_node(location)
			valid = room.visible and room.has_node("Party/dave") and room.texture.resource_path == "res://assets/rooms/" + file
			if location == "Kitchen":
				valid = valid and room.has_node("Party/nurse_edna")
		elif file == "room_10.png":
			valid = scene.get_node("Hall").visible and scene.has_node("Hall/Party/dave") \
				and not scene.get_node("Yard").visible and not scene.get_node("Fence").visible
		elif file in ["room_01.png", "room_44.png"]:
			await create_timer(0.25).timeout
			var yard := file == "room_01.png"
			var room := scene.get_node("Yard" if yard else "Fence")
			valid = room.visible and not scene.get_node("Fence" if yard else "Yard").visible \
				and room.has_node("Party/dave") and not scene.get_node("SkipBriefing").visible \
				and scene.get_node("Fence/Party").get_child_count() == (2 if yard else 3)
		else:
			var view := scene.get_node("RoomView") as TextureRect
			var actor := scene.get_node("Bernard") as Node2D
			var start := actor.position.x
			var click := InputEventMouseButton.new()
			click.position = view.size * Vector2(0.65, 0.84)
			click.button_index = MOUSE_BUTTON_LEFT
			click.pressed = true
			root.push_input(click, true)
			click.pressed = false
			root.push_input(click, true)
			for i in 5:
				await process_frame
			valid = view.texture.resource_path == "res://assets/rooms/" + file and actor.position.x > start
		var music := scene.get_node("MansionMusic") as AudioStreamPlayer
		var outside := file in ["room_01.png", "room_44.png"]
		valid = valid and music.stream.loop and (music.playing and not music.stream_paused) != outside
		if file == "room_10.png":
			for key in [KEY_2, KEY_1]:
				var event := InputEventKey.new()
				event.keycode = key
				event.pressed = true
				root.push_input(event)
				await process_frame
				valid = valid and scene.get_node("Exterior").playing == (key == KEY_2)
				valid = valid and (music.playing and not music.stream_paused) == (key == KEY_1)
		if not valid:
			push_error(path)
			quit(1)
			return
		count += 1
	if count == 0 or change_scene_to_file("res://scenes/opening.tscn") != OK:
		quit(1)
		return
	await scene_changed
	if not current_scene.get_node("Selection").visible or current_scene.get_node("MansionMusic").playing:
		quit(1)
		return
	OS.delay_msec(150) # Let the audio thread release the exterior stream under --fixed-fps.
	print("OK rooms: ", count, " + F5")
	quit()

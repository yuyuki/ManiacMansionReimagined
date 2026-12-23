extends SceneTree
# Run with a graphics driver. Each pose has a transparent background and a fixed floor.
func _initialize():
    call_deferred("capture")

func capture():
    var args = OS.get_cmdline_user_args()
    var id = args[0]
    var folder = args[1]
    var scene = load("res://assets/sprites/%s/%s.tscn" % [id, id])
    if not scene:
        quit(1)
        return
    var view = SubViewport.new()
    view.size = Vector2i(480, 560)
    view.transparent_bg = true
    view.render_target_update_mode = SubViewport.UPDATE_ALWAYS
    root.add_child(view)
    var actor = scene.instantiate()
    actor.position = Vector2(240, 520)
    view.add_child(actor)
    var player = actor.get_node("AnimationPlayer")
    player.callback_mode_process = AnimationMixer.ANIMATION_CALLBACK_MODE_PROCESS_MANUAL
    var skeleton = actor.get_node("Skeleton")
    # Foot isolation must not toggle the separate front and back views.
    var art = skeleton.find_children("*", "Sprite2D") + skeleton.find_children("*", "Polygon2D")
    var shoes = skeleton.has_node("shoe")
    var joined = not shoes and not skeleton.has_node("Hip/ThighR/ShinR/FootR/Art")
    var points = {}
    for clip in ["idle", "walk"]:
        player.play(clip, 0.0)
        var count = 16 if clip == "idle" else 24
        for i in count:
            player.seek(player.get_animation(clip).length * i / count, true)
            await RenderingServer.frame_post_draw
            var key = "%s_%02d" % [clip, i]
            var joints = {}
            for n in skeleton.get_bone_count():
                var bone = skeleton.get_bone(n)
                var p = bone.global_position
                joints[bone.name] = [p.x, p.y]
                if bone.name == "FarHip":
                    joints["FarHip_offset"] = bone.position.x
                if bone.name.begins_with("Toe"):
                    joints[bone.name + "_flex"] = -bone.rotation
                if bone.name.begins_with("Foot"):
                    joints[bone.name + "_angle"] = bone.global_rotation
            points[key] = joints
            if view.get_texture().get_image().save_png(folder + "/" + key + ".png") != OK:
                quit(1)
                return
            # Isolate each foot, even when occluded by the other leg.
            for side in ["R", "L"]:
                for item in art:
                    if shoes:
                        item.visible = item.name == ("shoe" if side == "R" else "shoe_left")
                    elif joined:
                        item.visible = item.name == ("leg" if side == "R" else "leg_left")
                    else:
                        item.visible = item.get_parent().name == "Foot" + side
                await RenderingServer.frame_post_draw
                var path = folder + "/" + key + "_foot" + side + ".png"
                if view.get_texture().get_image().save_png(path) != OK:
                    quit(1)
                    return
                # Fred's cuff must cover the shoe upper. Isolate the same
                # trouser leg together with the shoe to measure the overlap.
                if id == "dr_fred":
                    for item in art:
                        if item.name == ("leg" if side == "R" else "leg_left"):
                            item.visible = true
                    await RenderingServer.frame_post_draw
                    if view.get_texture().get_image().save_png(folder + "/" + key + "_cuff" + side + ".png") != OK:
                        quit(1)
                        return
                    for item in art:
                        item.visible = item.name == ("leg" if side == "R" else "leg_left")
                    await RenderingServer.frame_post_draw
                    if view.get_texture().get_image().save_png(folder + "/" + key + "_trouser" + side + ".png") != OK:
                        quit(1)
                        return
            for item in art:
                item.visible = true
            actor.scale.x = -1
            await RenderingServer.frame_post_draw
            for direction in ["Front", "Back"]:
                var other_view = actor.get_node_or_null(direction)
                if other_view and other_view.is_visible_in_tree():
                    push_error("%s_reverse: unexpected %s view" % [key, direction])
                    quit(1)
                    return
            var reverse = folder + "/" + key + "_reverse.png"
            if view.get_texture().get_image().save_png(reverse) != OK:
                quit(1)
                return
            actor.scale.x = 1
    var file = FileAccess.open(folder + "/joints.json", FileAccess.WRITE)
    file.store_string(JSON.stringify(points))
    file.close()
    quit()

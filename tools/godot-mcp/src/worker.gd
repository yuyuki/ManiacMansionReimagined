extends SceneTree

# Adapted from Coding-Solo/godot-mcp: isolated command-line SceneTree worker.
const MARKER = "MCP_RESULT:"

func _initialize():
    call_deferred("_run")

func fail(message: String):
    printerr(message)
    quit(1)

func pair(value: Vector2) -> Array:
    return [value.x, value.y]

func describe(node: Node, result: Array):
    if node is Node2D:
        var info = {
            "path": str(node.get_path()),
            "kind": node.get_class(),
            "position": pair(node.position),
            "globalPosition": pair(node.global_position),
            "rotation": node.rotation_degrees,
            "scale": pair(node.scale),
            "visible": node.visible,
            "zIndex": node.z_index
        }
        if node is Sprite2D:
            info["texture"] = node.texture.resource_path if node.texture else null
            info["pivot"] = pair(-node.offset)
        result.append(info)
    for child in node.get_children():
        describe(child, result)

func _run():
    var args = OS.get_cmdline_user_args()
    if args.size() != 1:
        fail("Expected one JSON argument")
        return
    var request = JSON.parse_string(args[0])
    if not request is Dictionary:
        fail("Invalid request")
        return
    var packed = load("res://rig.tscn") as PackedScene
    if packed == null:
        fail("Cannot load rig scene")
        return
    var viewport = SubViewport.new()
    viewport.size = Vector2i(int(request.get("width", 400)), int(request.get("height", 400)))
    viewport.transparent_bg = true
    viewport.render_target_update_mode = SubViewport.UPDATE_ALWAYS
    viewport.disable_3d = true
    root.add_child(viewport)
    var rig = packed.instantiate()
    if rig == null:
        fail("Cannot instantiate rig")
        return
    viewport.add_child(rig)
    var player = rig.get_node("AnimationPlayer") as AnimationPlayer
    if request.has("clip"):
        if not player.has_animation(request.clip):
            fail("Unknown clip")
            return
        player.play(request.clip)
        player.pause()
        player.seek(float(request.time), true)
    var nodes: Array = []
    describe(rig, nodes)
    var result = {"nodes": nodes, "clips": Array(player.get_animation_list())}
    if request.get("capture", false):
        await RenderingServer.frame_post_draw
        var image = viewport.get_texture().get_image()
        if image == null or image.is_empty() or image.get_size() != viewport.size:
            fail("Godot did not render the requested image")
            return
        if image.save_png(request.capturePath) != OK:
            fail("Cannot save capture")
            return
        result["width"] = image.get_width()
        result["height"] = image.get_height()
    print(MARKER + JSON.stringify(result))
    quit()

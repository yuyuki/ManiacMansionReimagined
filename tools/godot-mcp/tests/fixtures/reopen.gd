extends SceneTree

func _initialize():
    call_deferred("_run")

func _run():
    var packed = load("res://mcp_animation/rig.tscn") as PackedScene
    if packed == null:
        quit(1)
        return
    var rig = packed.instantiate()
    root.add_child(rig)
    var arm = rig.get_node("Skeleton/Torso/Arm") as Bone2D
    var hand = arm.get_node("Hand") as Sprite2D
    var player = rig.get_node("AnimationPlayer") as AnimationPlayer
    if hand.texture.resource_path != "res://red.png" or hand.z_index != 3 or hand.offset != Vector2(-2, 0):
        quit(1)
        return
    player.play("pose")
    player.pause()
    player.seek(0.5, true)
    if abs(arm.rotation_degrees - 45.0) > 0.1:
        quit(1)
        return
    print("RIG_REOPENED")
    quit()

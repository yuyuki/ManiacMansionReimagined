extends Node2D

func _ready() -> void:
	for rig in [$Right, $Left]:
		var player := rig.get_node_or_null("AnimationPlayer") as AnimationPlayer
		if player == null:
			continue
		player.play("idle")
		player.seek(0.0, true)
		player.pause()
	get_viewport().size_changed.connect(layout)
	layout()

func layout() -> void:
	var area := get_viewport_rect().size
	scale = Vector2.ONE * minf(area.x / 1900.0, area.y / 900.0)
	position = (area - Vector2(1900.0, 900.0) * scale) * 0.5

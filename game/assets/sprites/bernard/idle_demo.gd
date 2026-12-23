extends Node2D

func _ready() -> void:
	start_idle($Front, &"idle_front", 0.0)
	start_idle($Right, &"idle", 0.6)
	start_idle($Back, &"idle_back", 0.9)
	start_idle($Left, &"idle", 1.15)
	get_viewport().size_changed.connect(layout)
	layout()

func start_idle(actor: Node2D, clip: StringName, phase: float) -> void:
	var player: AnimationPlayer = actor.get_node("AnimationPlayer")
	player.play(clip, 0.0)
	player.advance(0.0)
	player.seek(phase, true)

func layout() -> void:
	var area := get_viewport_rect().size
	scale = Vector2.ONE * minf(area.x / 1900.0, area.y / 900.0)
	position = (area - Vector2(1900.0, 900.0) * scale) * 0.5

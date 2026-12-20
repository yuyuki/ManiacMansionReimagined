extends Node2D

const WALK_SPEED := 816.0 * 0.32
const REST := 3.0
const TRAVEL := 2.0
var elapsed := 0.0
var direction := 1.0

func _ready() -> void:
    $Bernard.position = Vector2(-WALK_SPEED * TRAVEL * 0.5, 220)
    get_viewport().size_changed.connect(layout)
    layout()

func layout() -> void:
    var area := get_viewport_rect().size
    scale = Vector2.ONE * minf(area.x / 960.0, area.y / 540.0)
    position = area * 0.5
    queue_redraw()

func _draw() -> void:
    draw_rect(Rect2(-2000,-1200,4000,2400), Color("efe7d9"))
    draw_rect(Rect2(-2000,191,4000,1000), Color("ded2be"))
    draw_set_transform(Vector2($Bernard.position.x, 219), 0.0, Vector2(1, 0.09))
    draw_circle(Vector2.ZERO, 99, Color("46384920"))
    draw_circle(Vector2.ZERO, 68, Color("46384918"))

func _process(delta: float) -> void:
    elapsed += delta
    if elapsed >= REST + TRAVEL:
        elapsed -= REST + TRAVEL
        direction *= -1.0
    var player: AnimationPlayer = $Bernard/AnimationPlayer
    var clip := &"walk" if elapsed >= REST else &"idle"
    if player.current_animation != clip:
        player.play(clip, 0.15)
        if clip == &"walk":
            # Blend around the passing pose with the support foot under the hip.
            player.seek(0.175, true)
    if elapsed > 0.5:
        $Bernard.scale.x = direction
    $Bernard.position = Vector2(direction * WALK_SPEED * (maxf(0, elapsed - REST) - TRAVEL * 0.5), 220)
    queue_redraw()

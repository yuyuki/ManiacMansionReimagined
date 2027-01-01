using Godot;

namespace ManiacMansionReimagined.Rooms;

// Local to room 05. Multiply the finished scenery, switches and party together.
internal partial class LibraryLighting : ColorRect
{
    private readonly ShaderMaterial _light = new() { Shader = new Shader { Code = LightingShader } };
    private Vector2 _cursor = Vector2.Inf;
    private Vector2 _lamps;
    private bool _torchOn;

    public LibraryLighting()
    {
        Size = new(1536, 1024);
        MouseFilter = MouseFilterEnum.Ignore;
        ZIndex = 63; // Below speech (64), hover (65) and menus.
        Material = _light;
    }

    internal void Refresh(bool leftOn, bool rightOn, bool torchOn)
    {
        _lamps = new(leftOn ? 1 : 0, rightOn ? 1 : 0);
        _torchOn = torchOn;
        _light.SetShaderParameter("lamps", _lamps);
        _light.SetShaderParameter("torch_on", torchOn);
        SetProcess(torchOn);
        if (torchOn && IsInsideTree()) UpdateCursor();
    }

    // Sample the same falloff as the shader, excluding ambient light and door glints.
    internal bool IsIlluminated(Vector2 point, Vector2? cursor = null)
    {
        float light = 0;
        if (_lamps.X > 0) light += Lamp(point, 254);
        if (_lamps.Y > 0) light += Lamp(point, 1387);
        if (_torchOn)
        {
            float radius = point.DistanceTo(cursor ?? _cursor);
            float spot = 1 - Mathf.SmoothStep(58, 179, radius);
            float spill = 1 - Mathf.SmoothStep(45, 256, radius);
            light += 0.83f * spot + 0.17f * spill;
        }
        return light >= 0.20f;
    }

    private static float Lamp(Vector2 point, float x)
    {
        static float Pool(Vector2 offset, Vector2 radii) => Mathf.Exp(-(offset / radii).LengthSquared());
        Vector2 bulb = point - new Vector2(x, 278);
        float spread = 78 + Mathf.Max(-bulb.Y, 0) * 0.86f;
        float cone = Pool(bulb, new(spread, 250));
        float wall = Pool(bulb - new Vector2(0, 73), new(488, 465));
        float floor = Pool(point - new Vector2(x, 644), new(460, 216));
        return 0.44f * cone + 0.87f * wall + 0.35f * floor;
    }

    public override void _Process(double delta)
    {
        if (IsVisibleInTree()) UpdateCursor();
    }

    private void UpdateCursor()
    {
        Vector2 cursor = GetLocalMousePosition();
        if (_cursor == cursor) return;
        _cursor = cursor;
        _light.SetShaderParameter("cursor", cursor);
    }

    private const string LightingShader = """
        shader_type canvas_item;
        render_mode unshaded, blend_mul;

        uniform vec2 lamps;
        uniform vec2 cursor;
        uniform bool torch_on;

        float pool(vec2 offset, vec2 radii) {
            vec2 d = offset / radii;
            return exp(-dot(d, d));
        }

        float lamp(vec2 p, float x) {
            // Upward-facing shade, diffuse wall bounce, then an elongated pool on the carpet.
            vec2 bulb = p - vec2(x, 278.0);
            float spread = 78.0 + max(-bulb.y, 0.0) * 0.86;
            float cone = pool(bulb, vec2(spread, 250.0));
            float wall = pool(bulb - vec2(0.0, 73.0), vec2(488.0, 465.0));
            float floor_light = pool(p - vec2(x, 644.0), vec2(460.0, 216.0));
            return 0.44 * cone + 0.87 * wall + 0.35 * floor_light;
        }

        void fragment() {
            vec2 p = UV * vec2(1536.0, 1024.0);
            float warm = dot(lamps, vec2(lamp(p, 254.0), lamp(p, 1387.0)));
            vec3 light = vec3(0.008, 0.010, 0.018) + warm * vec3(1.09, 0.98, 0.84);
            if (torch_on) {
                float radius = distance(p, cursor);
                float spot = 1.0 - smoothstep(58.0, 179.0, radius);
                float spill = 1.0 - smoothstep(45.0, 256.0, radius);
                light += vec3(0.91, 0.96, 1.0) * (0.83 * spot + 0.17 * spill);
            } else if (lamps.x + lamps.y == 0.0) {
                // Preserve just the exit handle glints when the player has no light.
                light += vec3(0.39) * pool(p - vec2(112.0, 422.0), vec2(23.0, 10.0));
            }
            COLOR = vec4(min(light, vec3(1.0)), 1.0);
        }
        """;
}

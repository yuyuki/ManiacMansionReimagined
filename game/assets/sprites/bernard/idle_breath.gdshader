shader_type canvas_item;

uniform float breath_pixels = 0.0;
uniform float fixed_row = 0.55;
varying vec4 tint;

void vertex() {
	tint = COLOR;
}

void fragment() {
	// Gradually attenuate breathing toward the belt. The legs and feet retain
	// their exact source coordinates throughout the loop.
	float weight = 1.0 - smoothstep(0.0, fixed_row, UV.y);
	vec2 source_uv = UV - vec2(0.0, breath_pixels * TEXTURE_PIXEL_SIZE.y * weight);
	COLOR = source_uv.y < 0.0 ? vec4(0.0) : texture(TEXTURE, source_uv) * tint;
}

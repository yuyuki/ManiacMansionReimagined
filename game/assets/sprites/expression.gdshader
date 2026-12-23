shader_type canvas_item;

// Canvas coordinates measured on the open-eyed source, before any mirroring.
uniform vec4 corners;
uniform vec4 other_corners;
uniform vec2 lip_centers;
uniform float jaw = 0.0;
uniform float reaction = 0.0;
uniform float breath_pixels = 0.0;
uniform float fixed_row = 0.55;
uniform bool full_body = false;
varying vec4 tint;
varying flat float side;

void vertex() {
	tint = COLOR;
	side = step(0.0, -determinant(mat2(MODEL_MATRIX[0].xy, MODEL_MATRIX[1].xy)));
	// Reserve room for the recoil above and either side of the original quad.
	if (full_body) {
		VERTEX += (UV - vec2(0.5)) * 0.16 / TEXTURE_PIXEL_SIZE;
		UV += (UV - vec2(0.5)) * 0.16;
	}
}

void fragment() {
	vec2 uv = UV;
	if (full_body) {
		float upper = 1.0 - smoothstep(0.0, fixed_row, uv.y);
		uv.y -= upper * (breath_pixels * TEXTURE_PIXEL_SIZE.y - reaction * 0.052);
		uv.x += upper * reaction * 0.056;
	}
	vec4 lips = mix(corners, other_corners, side);
	float width = lips.z - lips.x;
	float aperture = 0.0;
	float relative_y = 0.0;
	float u = 0.0;
	if (width > 0.0 && jaw > 0.0) {
		vec2 pixel = uv / TEXTURE_PIXEL_SIZE;
		u = clamp((pixel.x - lips.x) / width, 0.0, 1.0);
		float arch = 4.0 * u * (1.0 - u);
		float curve = mix(lip_centers.x, lip_centers.y, side) - (lips.y + lips.w) * 0.5;
		float seam = mix(lips.y, lips.w, u) + curve * arch;
		// Lower the corners in fear and round the opening for a gasp.
		float grimace = max(0.0, -reaction);
		float gasp = max(0.0, reaction);
		float bend = -grimace * (curve + width * 0.06) * arch;
		aperture = jaw * width * 0.19 * mix(arch, arch * arch * arch, gasp);
		relative_y = pixel.y - seam - bend - aperture * 0.32;
		float distance_from_lips = abs(relative_y) - aperture;
		float falloff = 1.0 - smoothstep(0.0, width * 0.42, distance_from_lips);
		uv.y -= falloff * (bend + aperture * (0.32 + sign(relative_y))) * TEXTURE_PIXEL_SIZE.y;
	}
	vec4 paint = texture(TEXTURE, clamp(uv, vec2(0.0), vec2(1.0)));
	if (aperture > 0.0) {
		float t = relative_y / aperture;
		vec3 inside = mix(vec3(0.13, 0.028, 0.055), vec3(0.36, 0.065, 0.09), smoothstep(-1.0, 1.0, t));
		float tongue = smoothstep(0.35, 0.55, t - 3.0 * (u - 0.5) * (u - 0.5));
		inside = mix(inside, vec3(0.82, 0.26, 0.31), tongue);
		float teeth = 1.0 - smoothstep(-0.63, -0.5, t);
		teeth = mix(teeth, 1.0 - smoothstep(0.45, 0.60, t), max(0.0, -reaction));
		inside = mix(inside, vec3(0.98, 0.93, 0.84), teeth * (1.0 - max(0.0, reaction)));
		float edge = smoothstep(0.0, 1.5, aperture - abs(relative_y));
		paint.rgb = mix(paint.rgb, inside, edge);
	}
	if (any(lessThan(uv, vec2(0.0))) || any(greaterThan(uv, vec2(1.0)))) {
		paint = vec4(0.0);
	}
	COLOR = paint * tint;
}

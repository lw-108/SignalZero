shader_type canvas_item;

uniform float signal_strength : hint_range(0.0, 1.0) = 1.0;
uniform float scanline_density = 180.0;

float random(vec2 uv) {
    return fract(sin(dot(uv.xy, vec2(12.9898, 78.233))) * 43758.5453123);
}

void fragment() {
    float interference = 1.0 - signal_strength;
    vec2 uv = UV;

    // Horizontal jitter as signal drops
    float jitter = (random(vec2(TIME * 15.0, uv.y)) - 0.5) * 0.03 * interference;
    uv.x += jitter;

    // Chromatic aberration (RGB split)
    float split = 0.008 * interference;
    float r = texture(TEXTURE, uv + vec2(split, 0.0)).r;
    float g = texture(TEXTURE, uv).g;
    float b = texture(TEXTURE, uv - vec2(split, 0.0)).b;
    vec3 col = vec3(r, g, b);

    // Scanlines
    float scanline = sin(uv.y * scanline_density * 3.14159) * 0.08;
    col -= scanline;

    // Static snow noise
    float noise = random(uv + vec2(TIME * 10.0, TIME * 5.0));
    col = mix(col, vec3(noise), interference * 0.65);

    COLOR = vec4(col, 1.0);
}

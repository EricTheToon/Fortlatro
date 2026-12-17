#if defined(VERTEX) || __VERSION__ > 100 || defined(GL_FRAGMENT_PRECISION_HIGH)
	#define MY_HIGHP_OR_MEDIUMP highp
#else
	#define MY_HIGHP_OR_MEDIUMP mediump
#endif

// Named after the shader key (no mod prefix): SMODS.Shader({ key = 'frozen' })
extern MY_HIGHP_OR_MEDIUMP vec2 frozen;
extern MY_HIGHP_OR_MEDIUMP number dissolve;
extern MY_HIGHP_OR_MEDIUMP number time;
extern MY_HIGHP_OR_MEDIUMP vec4 texture_details;
extern MY_HIGHP_OR_MEDIUMP vec2 image_details;
extern bool shadow;
extern MY_HIGHP_OR_MEDIUMP vec4 burn_colour_1;
extern MY_HIGHP_OR_MEDIUMP vec4 burn_colour_2;

// ---------------------------------------------------------------
// Small noise helpers for the frost texture
// ---------------------------------------------------------------
float fz_hash(vec2 p)
{
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
}

float fz_noise(vec2 p)
{
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(
        mix(fz_hash(i),                 fz_hash(i + vec2(1.0, 0.0)), f.x),
        mix(fz_hash(i + vec2(0.0, 1.0)), fz_hash(i + vec2(1.0, 1.0)), f.x),
        f.y);
}

// ---------------------------------------------------------------
// Standard Balatro dissolve handling (needed for cards dissolving)
// ---------------------------------------------------------------
vec4 dissolve_mask(vec4 tex, vec2 texture_coords, vec2 uv)
{
    if (dissolve < 0.001) {
        return vec4(shadow ? vec3(0., 0., 0.) : tex.xyz, shadow ? tex.a * 0.3 : tex.a);
    }

    float adjusted_dissolve = (dissolve * dissolve * (3. - 2. * dissolve)) * 1.02 - 0.01;

    float t = time * 10.0 + 2003.;
    vec2 floored_uv = (floor((uv * texture_details.ba))) / max(texture_details.b, texture_details.a);
    vec2 uv_scaled_centered = (floored_uv - 0.5) * 2.3 * max(texture_details.b, texture_details.a);

    vec2 field_part1 = uv_scaled_centered + 50. * vec2(sin(-t / 143.6340), cos(-t / 375.6930));
    vec2 field_part2 = uv_scaled_centered + 50. * vec2(cos( t /  53.1630), cos( t /  61.1990));
    vec2 field_part3 = uv_scaled_centered + 50. * vec2(sin( t /  33.7040), sin(-t / 123.7410));

    float field = (1. + (
        cos(length(field_part1) / 19.483) + sin(length(field_part2) / 33.155) * cos(field_part2.y / 15.73) +
        cos(length(field_part3) / 27.193) * sin(field_part3.x / 21.92))) / 2.;
    vec2 borders = vec2(0.2, 0.8);

    float res = (.5 + .5 * cos((adjusted_dissolve) / 82.612 + (field + -.5) * 3.14))
        - (floored_uv.x > borders.y ? (floored_uv.x - borders.y) * (5.5 * (1. - adjusted_dissolve)) : 0.)
        - (floored_uv.y > borders.y ? (floored_uv.y - borders.y) * (5.5 * (1. - adjusted_dissolve)) : 0.)
        - (floored_uv.x < borders.x ? (borders.x - floored_uv.x) * (5.5 * (1. - adjusted_dissolve)) : 0.)
        - (floored_uv.y < borders.x ? (borders.x - floored_uv.y) * (5.5 * (1. - adjusted_dissolve)) : 0.);

    if (tex.a > 0.01 && burn_colour_1.a > 0.01 && !shadow && res < adjusted_dissolve + 0.8 * (0.5 - abs(adjusted_dissolve - 0.5)) && res > adjusted_dissolve) {
        if (!shadow && res < adjusted_dissolve + 0.5 * (0.5 - abs(adjusted_dissolve - 0.5)) && res > adjusted_dissolve) {
            tex.rgba = burn_colour_1.rgba;
        } else if (burn_colour_2.a > 0.01) {
            tex.rgba = burn_colour_2.rgba;
        }
    }

    return vec4(shadow ? vec3(0., 0., 0.) : tex.xyz, res > adjusted_dissolve ? (shadow ? tex.a * 0.3 : tex.a) : .0);
}

// ---------------------------------------------------------------
// Frozen effect
// ---------------------------------------------------------------
vec4 effect(vec4 colour, Image texture, vec2 texture_coords, vec2 screen_coords)
{
    vec4 tex = Texel(texture, texture_coords);
    vec2 uv = (((texture_coords) * (image_details)) - texture_details.xy * texture_details.ba) / texture_details.ba;

    // 1. Cold, desaturated base colour
    float lum = dot(tex.rgb, vec3(0.299, 0.587, 0.114));
    vec3 icy = mix(tex.rgb, vec3(lum) * vec3(0.75, 0.92, 1.12), 0.6);
    icy = mix(icy, vec3(0.45, 0.75, 1.0), 0.22);

    // 2. Frost buildup: thicker at the edges, patchy in the middle
    float frost_noise = fz_noise(uv * 14.0) * 0.6 + fz_noise(uv * 38.0) * 0.4;
    float edge = max(abs(uv.x - 0.5), abs(uv.y - 0.5)) * 2.0;
    float frost_amount = smoothstep(0.45, 1.05, edge + frost_noise * 0.45);
    icy = mix(icy, vec3(0.88, 0.96, 1.0), frost_amount * 0.75);

    // 3. Ice cracks / crystal veins
    float ridge = abs(fz_noise(uv * 9.0 + 3.7) - 0.5);
    float cracks = smoothstep(0.035, 0.0, ridge);
    icy += vec3(0.65, 0.85, 1.0) * cracks * 0.45;

    // 4. Slow glossy shine band that moves as the card tilts
    float band = sin((uv.x + uv.y) * 6.0 + frozen.x * 10.0);
    band = smoothstep(0.82, 1.0, band);
    icy += vec3(0.8, 0.92, 1.0) * band * 0.3;

    // 5. Twinkling ice sparkles
    vec2 cell = floor(uv * 28.0);
    float s = fz_hash(cell);
    float twinkle = step(0.985, s) * (0.5 + 0.5 * sin(frozen.y * 3.0 + s * 40.0));
    icy += vec3(1.0) * twinkle * 0.9;

    tex.rgb = clamp(icy, 0.0, 1.0);

    return dissolve_mask(tex * colour, texture_coords, uv);
}

extern MY_HIGHP_OR_MEDIUMP vec2 mouse_screen_pos;
extern MY_HIGHP_OR_MEDIUMP float hovering;
extern MY_HIGHP_OR_MEDIUMP float screen_scale;

#ifdef VERTEX
vec4 position(mat4 transform_projection, vec4 vertex_position)
{
    if (hovering <= 0.) {
        return transform_projection * vertex_position;
    }
    float mid_dist = length(vertex_position.xy - 0.5 * love_ScreenSize.xy) / length(love_ScreenSize.xy);
    vec2 mouse_offset = (vertex_position.xy - mouse_screen_pos.xy) / screen_scale;
    float scale = 0.2 * (-0.03 - 0.3 * max(0., 0.3 - mid_dist))
        * hovering * (length(mouse_offset) * length(mouse_offset)) / (2. - mid_dist);

    return transform_projection * vertex_position + vec4(0, 0, 0, scale);
}
#endif
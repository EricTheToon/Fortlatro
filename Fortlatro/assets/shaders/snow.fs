#if defined(VERTEX) || __VERSION__ > 100 || defined(GL_FRAGMENT_PRECISION_HIGH)
    #define MY_HIGHP_OR_MEDIUMP highp
#else
    #define MY_HIGHP_OR_MEDIUMP mediump
#endif

extern MY_HIGHP_OR_MEDIUMP number time;

const float FALL_DIRECTION = 1.0;

float hash21(vec2 p)
{
    p = fract(p * vec2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return fract(p.x * p.y);
}

// One layer of snow: a grid of cells, each with at most one flake
float snow_layer(vec2 uv, float scale, float speed, float seed)
{
    vec2 p = uv * scale;

    // fall + gentle sideways sway
    p.y -= FALL_DIRECTION * time * speed;
    p.x += sin(time * 0.6 + p.y * 0.8 + seed * 6.0) * 0.35;

    vec2 id = floor(p);
    vec2 f = fract(p) - 0.5;

    float rnd = hash21(id + seed);
    vec2 offset = (vec2(hash21(id + seed + 1.7), hash21(id + seed + 3.1)) - 0.5) * 0.6;

    float radius = mix(0.05, 0.13, hash21(id + seed + 5.3));
    float dist = length(f - offset);

    float flake = smoothstep(radius, radius * 0.25, dist);

    // not every cell gets a flake
    return flake * step(0.45, rnd);
}

vec4 effect(vec4 colour, Image texture, vec2 texture_coords, vec2 screen_coords)
{
    float aspect = love_ScreenSize.x / love_ScreenSize.y;
    vec2 uv = texture_coords;
    uv.x *= aspect;

    // far -> near: smaller, slower, dimmer -> bigger, faster, brighter
    float snow = 0.0;
    snow += snow_layer(uv, 26.0, 0.35, 0.0) * 0.45;
    snow += snow_layer(uv, 16.0, 0.55, 10.0) * 0.70;
    snow += snow_layer(uv, 9.0,  0.85, 20.0) * 1.00;
    snow = clamp(snow, 0.0, 1.0);

    // faint cold haze where there's no flake, white where there is
    vec3 rgb = mix(vec3(0.55, 0.70, 1.0), vec3(0.95, 0.97, 1.0), snow);
    float alpha = mix(0.06, 1.0, snow);

    return vec4(rgb, alpha) * colour;
}
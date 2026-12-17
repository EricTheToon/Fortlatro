#if defined(VERTEX) || __VERSION__ > 100 || defined(GL_FRAGMENT_PRECISION_HIGH)
    #define MY_HIGHP_OR_MEDIUMP highp
#else
    #define MY_HIGHP_OR_MEDIUMP mediump
#endif

extern MY_HIGHP_OR_MEDIUMP float slender_strength; // 0 = nothing, 1 = he's right behind you
extern MY_HIGHP_OR_MEDIUMP float slender_time;

float hash(vec2 p)
{
    p = fract(p * vec2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return fract(p.x * p.y);
}

vec4 effect(vec4 colour, Image texture, vec2 uv, vec2 screen_coords)
{
    float s = clamp(slender_strength, 0.0, 1.0);
    if (s < 0.001) return Texel(texture, uv) * colour;

    float s2 = s * s;
    float t = slender_time;

    // --- glitch bursts: random ticks, near-constant at high strength ---
    float tick  = floor(t * 10.0);
    float burst = step(0.85 - 0.65 * s, hash(vec2(tick, 3.7)));

    // horizontal tearing in random bands, only during bursts
    float band  = floor(uv.y * 28.0);
    float brand = hash(vec2(band, tick));
    float tear  = (brand - 0.5) * 0.28 * s * burst;

    // constant wobble that gets sickening at the top end
    float wobble = sin(uv.y * 38.0 + t * 3.0) * 0.009 * s
                 + sin(uv.y * 9.0 - t * 2.3) * 0.012 * s2;

    vec2 p = vec2(uv.x + tear + wobble, uv.y);

    // --- chromatic aberration ---
    float ca = 0.0015 + 0.03 * s * (0.35 + burst);
    float r = Texel(texture, p + vec2( ca, 0.0)).r;
    vec4  gs = Texel(texture, p);
    float b = Texel(texture, p - vec2( ca, 0.0)).b;
    vec3 col = vec3(r, gs.g, b);

    // --- smear/blur so text and cards become unreadable ---
    float rad = 0.014 * s2;
    vec3 blur = ( Texel(texture, p + vec2( rad, 0.0)).rgb
                + Texel(texture, p - vec2( rad, 0.0)).rgb
                + Texel(texture, p + vec2(0.0,  rad * 1.8)).rgb
                + Texel(texture, p - vec2(0.0,  rad * 1.8)).rgb ) * 0.25;
    col = mix(col, blur, 0.85 * s2);

    // --- desaturate + darken hard ---
    float lum = dot(col, vec3(0.299, 0.587, 0.114));
    col = mix(col, vec3(lum), 0.9 * s);
    col *= 1.0 - 0.55 * s;

    // --- vignette closes in to a small circle, with a heartbeat pulse ---
    float d = distance(uv, vec2(0.5, 0.5));
    float v = smoothstep(0.2, 0.8, d * (1.0 + 2.2 * s));
    float pulse = 0.5 + 0.5 * sin(t * (2.0 + 8.0 * s));
    col *= 1.0 - v * (0.3 + 0.7 * s) - 0.18 * s2 * pulse;

    // --- static / film grain ---
    float n = hash(floor(screen_coords / 2.0) + floor(t * 30.0));
    float grain = (0.04 + 0.55 * s2) * (0.5 + burst);
    col += (n - 0.5) * grain;

    // --- static flashes get frequent at high strength ---
    float flash = step(1.0 - 0.14 * s2, hash(vec2(floor(t * 12.0), 9.1)));
    col = mix(col, vec3(n), flash * 0.85);

    return vec4(clamp(col, 0.0, 1.0), gs.a) * colour;
}
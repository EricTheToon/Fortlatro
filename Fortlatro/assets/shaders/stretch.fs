#if defined(VERTEX) || __VERSION__ > 100 || defined(GL_FRAGMENT_PRECISION_HIGH)
    #define MY_HIGHP_OR_MEDIUMP highp
#else
    #define MY_HIGHP_OR_MEDIUMP mediump
#endif

extern MY_HIGHP_OR_MEDIUMP float stretch_age;

const float K_START = 1.03;  
const float K_MAX   = 4.5;   
const float TAU     = 60.0;  // Matches slow scaling in Lua

vec4 effect(vec4 colour, Image texture, vec2 texture_coords, vec2 screen_coords)
{
    vec2 uv = texture_coords;

    float age = max(stretch_age, 0.0);
    float k   = K_START + (K_MAX - K_START) * (1.0 - exp(-age / TAU));
    k         = clamp(k, 0.5, 8.0);

    float e2 = exp(2.0 * k);
    float th = (e2 - 1.0) / (e2 + 1.0);

    float x = uv.x * 2.0 - 1.0;
    float y = clamp(x * th, -0.999999, 0.999999);
    float s = 0.5 * log((1.0 + y) / (1.0 - y)) / k;

    vec2 source_uv = vec2(s * 0.5 + 0.5, uv.y);

    return Texel(texture, source_uv) * colour;
}

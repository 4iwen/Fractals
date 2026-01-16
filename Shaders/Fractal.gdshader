shader_type canvas_item;

// ===== Uniforms =====
uniform vec2 u_center = vec2(-0.4, 0.0);
uniform float u_scale = 1.0;
uniform float u_aspect = 1.0;
uniform int u_max_iterations : hint_range(1, 1024) = 128;
uniform int u_fractal_type : hint_range(0, 6) = 0;
uniform vec2 u_julia_c = vec2(-0.4, 0.6);
uniform float u_color_offset = 0.0;
uniform float u_power = 3.0;
uniform int u_color_scheme : hint_range(0, 4) = 0;
uniform bool u_smooth_coloring = true;

// ===== Color palettes =====
vec3 palette_rainbow(float t) {
    return vec3(
    0.5 + 0.5 * cos(6.28318 * (t + 0.0)),
    0.5 + 0.5 * cos(6.28318 * (t + 0.33)),
    0.5 + 0.5 * cos(6.28318 * (t + 0.66))
    );
}
vec3 palette_fire(float t) {
    return vec3(
    0.5 + 0.5 * cos(6.28318 * (t + 0.0)),
    0.5 + 0.5 * cos(6.28318 * (t + 0.1)),
    0.2 + 0.3 * cos(6.28318 * (t + 0.2))
    );
}
vec3 palette_ice(float t) {
    return vec3(
    0.2 + 0.3 * cos(6.28318 * (t + 0.5)),
    0.5 + 0.5 * cos(6.28318 * (t + 0.5)),
    0.7 + 0.3 * cos(6.28318 * (t + 0.6))
    );
}
vec3 palette_grayscale(float t) {
    float val = abs(fract(t + 0.5) * 2.0 - 1.0);
    return vec3(val);
}
vec3 palette_sunset(float t) {
    return vec3(
    0.7 + 0.3 * cos(6.28318 * (t + 0.0)),
    0.4 + 0.4 * cos(6.28318 * (t + 0.15)),
    0.3 + 0.2 * cos(6.28318 * (t + 0.4))
    );
}
vec3 get_palette_color(float t, int scheme) {
    if (scheme == 1) return palette_fire(t);
    else if (scheme == 2) return palette_ice(t);
    else if (scheme == 3) return palette_grayscale(t);
    else if (scheme == 4) return palette_sunset(t);
    else return palette_rainbow(t);
}

// ===== Escape-time fractals =====
vec3 compute_classic_fractal(vec2 c, int type, int maxit) {
    vec2 z;
    vec2 const_c;

    if (type == 1) { // Julia
        z = c;
        const_c = u_julia_c;
    } else {
        z = vec2(0.0);
        const_c = c;
    }

    float smoothing = 0.0;
    float orbit_dist = 1e10;
    bool escaped = false;

    for (int i = 0; i < 2000; i++) {
        if (i >= maxit) break;

        float x, y;

        // Multibrot
        if (type == 4) {
            float r = length(z);
            float theta = atan(z.y, z.x);
            float rn = pow(r, u_power);
            float ang = u_power * theta;
            x = rn * cos(ang) + const_c.x;
            y = rn * sin(ang) + const_c.y;
        }
        // Celtic
        else if (type == 5) {
            x = abs(z.x * z.x - z.y * z.y) + const_c.x;
            y = 2.0 * z.x * z.y + const_c.y;
        }
        // Burning Ship
        else if (type == 2) {
            z = vec2(abs(z.x), abs(z.y));
            x = z.x * z.x - z.y * z.y + const_c.x;
            y = 2.0 * z.x * z.y + const_c.y;
        }
        // Tricorn
        else if (type == 3) {
            x = z.x * z.x - z.y * z.y + const_c.x;
            y = -2.0 * z.x * z.y + const_c.y;
        }
        // Mandelbrot / Julia
        else {
            x = z.x * z.x - z.y * z.y + const_c.x;
            y = 2.0 * z.x * z.y + const_c.y;
        }

        z = vec2(x, y);

        float r2 = dot(z, z);

        if (r2 > 256.0) {
            if (u_smooth_coloring) {
                float log_zn = log(r2) * 0.5;
                float nu = log(log_zn / log(2.0)) / log(2.0);
                smoothing = float(i) + 1.0 - nu;
            } else {
                smoothing = float(i);
            }
            escaped = true;
            break;
        }
    }

    if (!escaped) {
        return vec3(0.0);
    }

    float t = pow(smoothing / float(maxit), 0.45);
    t += u_color_offset * 0.01;
    return get_palette_color(t, u_color_scheme);
}

// ===== Newton fractal =====
vec3 compute_newton_fractal(vec2 c, int maxit) {
    vec2 z = c;
    float smoothing = 0.0;
    bool converged = false;
    const vec2 r0 = vec2(1.0, 0.0);
    const vec2 r1 = vec2(-0.5,  0.86602540378); // e^{2pi i/3}
    const vec2 r2 = vec2(-0.5, -0.86602540378); // e^{4pi i/3}
    for (int i = 0; i < 2000; i++) {
        if (i >= maxit) break;
        float x = z.x;
        float y = z.y;
        float sx = x*x - y*y;
        float sy = 2.0 * x * y;
        float zx = sx * x - sy * y;
        float zy = sx * y + sy * x;
        float fx = zx - 1.0;
        float fy = zy;
        float dfx = 3.0 * sx;
        float dfy = 3.0 * sy;
        float denom = dfx*dfx + dfy*dfy + 1e-12;
        float numx = fx * dfx + fy * dfy;
        float numy = fy * dfx - fx * dfy;
        vec2 delta = vec2(numx / denom, numy / denom);
        z = z - delta;
        float d0 = distance(z, r0);
        float d1 = distance(z, r1);
        float d2 = distance(z, r2);
        if (d0 < 1e-3 || d1 < 1e-3 || d2 < 1e-3) {
            converged = true;
            if (u_smooth_coloring) smoothing = float(i) + 1.0 - log(max(d0, 1e-6)) ; else smoothing = float(i);
            int rootIdx = (d0 < d1 && d0 < d2) ? 0 : ((d1 < d2) ? 1 : 2);
            float t = (smoothing / float(maxit));
            t = clamp(pow(t, 0.6) + u_color_offset * 0.01, 0.0, 1.0);
            if (rootIdx == 0) return get_palette_color(t, u_color_scheme);
            else if (rootIdx == 1) return get_palette_color(fract(t + 0.33), u_color_scheme);
            else return get_palette_color(fract(t + 0.66), u_color_scheme);
        }
    }
    return vec3(0.0);
}

// ===== Fragment entry point =====
void fragment() {
    vec2 uv = UV * 2.0 - vec2(1.0);
    uv.x *= u_aspect;
    vec2 c = u_center + uv * u_scale;

    vec3 color;
    if (u_fractal_type == 6) { // Newton
        color = compute_newton_fractal(c, u_max_iterations);
    } else {
        color = compute_classic_fractal(c, u_fractal_type, u_max_iterations);
    }
    COLOR = vec4(color, 1.0);
}

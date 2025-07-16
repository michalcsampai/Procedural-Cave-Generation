shader_type canvas_item;

uniform sampler2D fog_mask;
uniform float fog_scale = 16.0;

uniform int blurKernel = 1;

uniform float blur_radius = 1.5;

void fragment() {
    vec2 texel_size = 1.0 / vec2(textureSize(fog_mask, 0));
    vec2 fog_uv = UV;

    // Sample a 3x3 grid around the current pixel to simulate blur
    float total = 0.0;
	int number =0;
    for (int x = -blurKernel; x <= blurKernel; x++) {
        for (int y = -blurKernel; y <= blurKernel; y++) {
            vec2 offset = vec2(float(x), float(y)) * texel_size * blur_radius;
            total += texture(fog_mask, fog_uv + offset).r;
			number++;
        }
    }

    float average = total / float(number);
    float alpha = 1.0 - average;
	if(alpha >0.95) COLOR = vec4(0.0, 0.0, 0.0, 1.0);
	else if(alpha >0.75 && alpha < 0.95) COLOR = vec4(0.0, 0.0, 0.0, 0.75);
	else if(alpha >0.5 && alpha < 0.75)COLOR = vec4(0.0, 0.0, 0.0, 0.5);
	else if(alpha > 0.25 && alpha < 0.5)COLOR = vec4(0.0, 0.0, 0.0, 0.25);
	else COLOR = vec4(0.0, 0.0, 0.0, 0.0);



	COLOR =vec4(0.0, 0.0, 0.0, alpha);
}
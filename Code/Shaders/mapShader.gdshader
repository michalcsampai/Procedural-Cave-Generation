shader_type canvas_item;

// Noise and decal tileset shader by Big Boy Games (Jesse)

uniform sampler2D noise : repeat_enable, filter_nearest;
uniform sampler2D texture_1 : repeat_enable, filter_nearest;
uniform sampler2D texture_2 : repeat_enable, filter_nearest;
uniform sampler2D texture_3 : repeat_enable, filter_nearest;
uniform float border_width = 0.05;
uniform vec3 border_col : source_color = vec3(0.0);
varying vec2 worldUV;

void vertex() {
	worldUV = (MODEL_MATRIX*vec4(VERTEX, 0.0, 1.0)).xy;
}

void fragment() {
	vec2 noiseCorrect = vec2(1.0,1.0)/vec2(textureSize(noise, 0));
	vec2 texture_1Correct = vec2(1.0,1.0)/vec2(textureSize(texture_1, 0));
	vec2 texture_2Correct = vec2(1.0,1.0)/vec2(textureSize(texture_2, 0));
	vec2 texture_3Correct = vec2(1.0,1.0)/vec2(textureSize(texture_3, 0));
	
	
	if(COLOR.r == 1.0)
	{
		if(texture(noise, worldUV*noiseCorrect).a > 0.45+border_width) COLOR.rgb = texture(texture_1, worldUV*texture_1Correct).rgb;
		else if(texture(noise, worldUV*noiseCorrect).a < 0.45f) COLOR.rgb = texture(texture_2, worldUV*texture_2Correct).rgb;
		else COLOR.rgb = border_col;
	}
	if(COLOR.g == 1.0)
	{
		COLOR.rgb = texture(texture_3, worldUV*texture_3Correct).rgb;
	}

	
}
shader_type canvas_item;

uniform sampler2D noise : repeat_enable, filter_nearest;
uniform sampler2D texture_1 : repeat_enable, filter_nearest;
uniform sampler2D texture_2 : repeat_enable, filter_nearest;
varying vec2 worldUV;

void vertex() {
		worldUV = (MODEL_MATRIX*vec4(VERTEX, 0.0, 1.0)).xy;
}

void fragment() {
	vec2 noiseCorrect = vec2(1.0,1.0)/vec2(textureSize(noise, 0));
	vec2 texture_1Correct = vec2(1.0,1.0)/vec2(textureSize(texture_1, 0));
	vec2 texture_2Correct = vec2(1.0,1.0)/vec2(textureSize(texture_2, 0));

	if(COLOR.g == 1.0)
	{
		if(texture(noise, worldUV*noiseCorrect).a > 0.35f)COLOR.rgb = texture(texture_1, worldUV*texture_1Correct).rgb;
		else if(texture(noise, worldUV*noiseCorrect).a < 0.4f)COLOR.rgb = texture(texture_1, worldUV*texture_1Correct).rgb;
		else
		{
			COLOR.rgb = vec3(0.0);
		}
	}
}

//void light() {
//	// Called for every pixel for every light affecting the CanvasItem.
//	// Uncomment to replace the default light processing function with this one.
//}

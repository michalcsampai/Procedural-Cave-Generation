shader_type canvas_item;

uniform sampler2D noise : repeat_enable, filter_nearest;
uniform sampler2D noise2 : repeat_enable, filter_nearest;
uniform sampler2D texture_1 : repeat_enable, filter_nearest;
uniform sampler2D texture_2 : repeat_enable, filter_nearest;
uniform vec3 border_col : source_color = vec3(0.0);
varying vec2 worldUV;





void vertex() {
		worldUV = (MODEL_MATRIX*vec4(VERTEX, 0.0, 1.0)).xy;
}

void fragment() {
	vec2 noiseCorrect = vec2(1.0,1.0)/vec2(textureSize(noise, 0));
	vec2 noise2Correct = vec2(1.0,1.0)/vec2(textureSize(noise2, 0));
	vec2 texture_1Correct = vec2(1.0,1.0)/vec2(textureSize(texture_1, 0));
	vec2 texture_2Correct = vec2(1.0,1.0)/vec2(textureSize(texture_2, 0));

	if(COLOR.g == 1.0f)
	{
		if(texture(noise, worldUV*noiseCorrect).a > 0.55f)
		{
			COLOR.rgb = texture(texture_1, worldUV*texture_1Correct).rgb;
		}
		else
		{
			COLOR.rgb = border_col;
		}

		//if(texture(noise2, worldUV*noise2Correct).r < 0.25f)
		//{
		//	COLOR.rgb = vec3(0.14f);//texture(texture_2, worldUV*texture_2Correct).rgb;
		//}
		//else
	}
	else if(COLOR.r == 1.0f)
	{
		COLOR.rgb = texture(texture_2, worldUV*texture_2Correct).rgb;
	}


}

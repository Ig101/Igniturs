#if OPENGL
	#define SV_POSITION POSITION
	#define VS_SHADERMODEL vs_3_0
	#define PS_SHADERMODEL ps_3_0
#else
	#define VS_SHADERMODEL vs_4_0_level_9_1
	#define PS_SHADERMODEL ps_4_0_level_9_1
#endif

Texture2D SpriteTexture;
float level;
bool xOrY;
#define INV_SQRT_2PI_X3 1.1968268412042980338198381798031

sampler2D SpriteTextureSampler = sampler_state
{
	Texture = <SpriteTexture>;
};

struct VertexShaderOutput
{
	float4 Position : SV_POSITION;
	float4 Color : COLOR0;
	float2 TextureCoordinates : TEXCOORD0;
};

float4 MainPS(VertexShaderOutput input) : COLOR
{
	//float BlurPower = 100;
	//float4 origin = tex2D(SpriteTextureSampler, input.TextureCoordinates);
	//	float brightness = (0.42*origin.r + 0.3*origin.g + 0.18*origin.b) / 2.0;
	//float3 delta = float3(origin.r - brightness, origin.g - brightness, origin.b - brightness);
	//origin = float4(origin.r-delta.r*level, origin.g-delta.g*level, origin.b-delta.b*level, origin.a);
	float sum = 0.0;
	float exp_value = -1.125;
	float sqrt_value = INV_SQRT_2PI_X3 / 2;
	float4 value = float4(0.0,0.0,0.0,0.0);
	for (int i = 1; i < 3; i++){
		float currentScale = exp(exp_value*i*i);
		float2 newCoor = float2(0, 0);
		if (xOrY)
		{
			newCoor.x = 0.002*i*level;
		}
		else
		{
			newCoor.y = 0.002*i*level;
		}
		value += currentScale*((tex2D(SpriteTextureSampler, input.TextureCoordinates + newCoor) +
			(tex2D(SpriteTextureSampler, input.TextureCoordinates - newCoor))));
		sum += currentScale;//offsets[i - 1];// * 2.0;//level * 2;
	}
	float correction = 1.0 / sqrt_value - 2.0*sum;
	value += tex2D(SpriteTextureSampler, input.TextureCoordinates);

	return value*sqrt_value*input.Color;
}

technique SpriteDrawing
{
	pass P0
	{
		PixelShader = compile PS_SHADERMODEL MainPS();
	}
};
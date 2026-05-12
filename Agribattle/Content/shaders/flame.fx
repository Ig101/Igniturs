#if OPENGL
	#define SV_POSITION POSITION
	#define VS_SHADERMODEL vs_3_0
	#define PS_SHADERMODEL ps_3_0
#else
	#define VS_SHADERMODEL vs_4_0_level_9_1
	#define PS_SHADERMODEL ps_4_0_level_9_1
#endif

Texture2D SpriteTexture;
float progress;
float seed;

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
	float4 color;
	float radius = sqrt((input.TextureCoordinates.x - 0.5)*(input.TextureCoordinates.x - 0.5) +
		(input.TextureCoordinates.y - 0.5)*(input.TextureCoordinates.y - 0.5)) + 
		sin(seed+input.TextureCoordinates.x+input.TextureCoordinates.y)/30;
	if (radius * 2 >= progress)
	{
		return tex2D(SpriteTextureSampler, input.TextureCoordinates) * input.Color;
	}
	else if (radius*2 >= progress - 0.05f)
	{
		return float4(0, 0, 0, 1);
	}
	else
	{
		return float4(0, 0, 0, 0);
	}
}

technique SpriteDrawing
{
	pass P0
	{
		PixelShader = compile PS_SHADERMODEL MainPS();
	}
};
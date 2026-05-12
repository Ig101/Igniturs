#if OPENGL
	#define SV_POSITION POSITION
	#define VS_SHADERMODEL vs_3_0
	#define PS_SHADERMODEL ps_3_0
#else
	#define VS_SHADERMODEL vs_4_0_level_9_1
	#define PS_SHADERMODEL ps_4_0_level_9_1
#endif

Texture2D SpriteTexture;
float progress; //0-2pi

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
	float atan1 = atan((input.TextureCoordinates.y - 0.5) / (input.TextureCoordinates.x - 0.5))+1.570796326795;
	if (input.TextureCoordinates.x - 0.5 < 0) atan1 = atan1 + 3.14159265359;
	if (atan1 > progress)
	{
		return float4(0, 0, 0, 0);
	}
	else
	{
		return tex2D(SpriteTextureSampler, input.TextureCoordinates) * input.Color;
	}
}

technique SpriteDrawing
{
	pass P0
	{
		PixelShader = compile PS_SHADERMODEL MainPS();
	}
};
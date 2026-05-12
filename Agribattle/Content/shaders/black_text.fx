#if OPENGL
	#define SV_POSITION POSITION
	#define VS_SHADERMODEL vs_3_0
	#define PS_SHADERMODEL ps_3_0
#else
	#define VS_SHADERMODEL vs_4_0_level_9_1
	#define PS_SHADERMODEL ps_4_0_level_9_1
#endif

Texture2D SpriteTexture;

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
	float4 tempColor = tex2D(SpriteTextureSampler, input.TextureCoordinates);
	float4 upColor = tex2D(SpriteTextureSampler, input.TextureCoordinates + float2(0.0027, 0.0054)) - tempColor;
	float4 upColor2 = tex2D(SpriteTextureSampler, input.TextureCoordinates + float2(0.0014, 0.0028)) - tempColor;
	float4 upColor3 = tex2D(SpriteTextureSampler, input.TextureCoordinates + float2(0.0007, 0.0014)) - tempColor;
	if (upColor.w < 0 || upColor2.w < 0 || upColor3.w < 0)
	{
		return float4(0, 0, 0, saturate(tempColor.w+0.5)) * input.Color;
	}
	else
	{
		return tempColor * input.Color;
	}
}

technique SpriteDrawing
{
	pass P0
	{
		PixelShader = compile PS_SHADERMODEL MainPS();
	}
};
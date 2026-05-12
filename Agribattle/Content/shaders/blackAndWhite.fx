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
	float4 origin = tex2D(SpriteTextureSampler, input.TextureCoordinates);
		float brightness = (0.42*origin.r + 0.3*origin.g + 0.18*origin.b) / 2.0;
	float3 delta = float3(origin.r - brightness, origin.g - brightness, origin.b - brightness);
	return float4(origin.r-delta.r*level, origin.g-delta.g*level, origin.b-delta.b*level, origin.a);
}

technique SpriteDrawing
{
	pass P0
	{
		PixelShader = compile PS_SHADERMODEL MainPS();
	}
};
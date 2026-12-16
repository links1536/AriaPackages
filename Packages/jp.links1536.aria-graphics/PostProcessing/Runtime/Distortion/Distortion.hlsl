#pragma once

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/CommonMaterial.hlsl"
#include "Packages/com.unity.render-pipelines.universal/Shaders/PostProcessing/Common.hlsl"

TEXTURE2D(_DistortionNormalTexture);
SAMPLER(sampler_DistortionNormalTexture);
float4 _DistortionNormalTexture_TexelSize;

float _DistortionPower;

TEXTURE2D(_DistortTexture0);
TEXTURE2D(_DistortTexture1);
TEXTURE2D(_DistortTexture2);
TEXTURE2D(_DistortTexture3);

struct FragOutput
{
	half4 target0	: SV_Target0;
#if DISTORT_TARGET_COUNT >= 2
	half4 target1	: SV_Target1;
#endif
#if DISTORT_TARGET_COUNT >= 3
	half4 target2	: SV_Target2;
#endif
#if DISTORT_TARGET_COUNT >= 4
	half4 target3	: SV_Target3;
#endif
};


Varyings vert(Attributes input)
{
	Varyings output = (Varyings)0;
	UNITY_SETUP_INSTANCE_ID(input);
	UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

#if SHADER_API_GLES
	float4 pos = input.positionOS;
	float2 uv = input.uv;
#else
	float4 pos = GetFullScreenTriangleVertexPosition(input.vertexID);
	float2 uv = GetFullScreenTriangleTexCoord(input.vertexID);
#endif

	output.positionCS = pos;
	output.texcoord = (uv);
	//output.texcoord = DYNAMIC_SCALING_APPLY_SCALEBIAS(uv);

	return output;
}

FragOutput frag(Varyings input)
{
	float2 distNormal = SAMPLE_TEXTURE2D_LOD(_DistortionNormalTexture, sampler_DistortionNormalTexture, input.texcoord, 0).xy * 2 - 1;
	float2 uv = input.texcoord + (distNormal * _DistortionPower);

	FragOutput output = (FragOutput)0;
	output.target0 = SAMPLE_TEXTURE2D_LOD(_DistortTexture0, sampler_PointClamp, uv, 0);
#if DISTORT_TARGET_COUNT >= 2
	output.target1 = SAMPLE_TEXTURE2D_LOD(_DistortTexture1, sampler_PointClamp, uv, 0);
#endif
#if DISTORT_TARGET_COUNT >= 3
	output.target2 = SAMPLE_TEXTURE2D_LOD(_DistortTexture2, sampler_PointClamp, uv, 0);
#endif
#if DISTORT_TARGET_COUNT >= 4
	output.target3 = SAMPLE_TEXTURE2D_LOD(_DistortTexture3, sampler_PointClamp, uv, 0);
#endif
	return output;
}

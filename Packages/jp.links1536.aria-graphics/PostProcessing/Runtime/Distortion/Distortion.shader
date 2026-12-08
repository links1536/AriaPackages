Shader "Hidden/Aria/PostProcessing/Distortion"
{
	SubShader
	{
		Tags
		{
			"RenderType" = "Opaque"
			"RenderPipeline" = "UniversalPipeline"
		}
		LOD 100

		Pass
		{
			Name "Distortion1"

			Blend One Zero
			ZWrite Off
			ZTest Always

			HLSLPROGRAM
			#define DISTORT_TARGET_COUNT 1
			#pragma vertex Vert
			#pragma fragment frag
			#include "Distortion.hlsl"
			ENDHLSL
		}

		Pass
		{
			Name "Distortion2"

			Blend One Zero
			ZWrite Off
			ZTest Always

			HLSLPROGRAM
			#define DISTORT_TARGET_COUNT 2
			#pragma vertex Vert
			#pragma fragment frag
			#include "Distortion.hlsl"
			ENDHLSL
		}

		Pass
		{
			Name "Distortion3"

			Blend One Zero
			ZWrite Off
			ZTest Always

			HLSLPROGRAM
			#define DISTORT_TARGET_COUNT 3
			#pragma vertex Vert
			#pragma fragment frag
			#include "Distortion.hlsl"
			ENDHLSL
		}

		Pass
		{
			Name "Distortion4"

			Blend One Zero
			ZWrite Off
			ZTest Always

			HLSLPROGRAM
			#define DISTORT_TARGET_COUNT 4
			#pragma vertex Vert
			#pragma fragment frag
			#include "Distortion.hlsl"
			ENDHLSL
		}
	}
}

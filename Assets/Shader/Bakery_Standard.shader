Shader "Bakery/Standard" {
	Properties {
		_Color ("Color", Vector) = (1,1,1,1)
		_MainTex ("Albedo", 2D) = "white" {}
		_Cutoff ("Alpha Cutoff", Range(0, 1)) = 0.5
		_Glossiness ("Smoothness", Range(0, 1)) = 0.5
		_GlossMapScale ("Smoothness Scale", Range(0, 1)) = 1
		[Enum(Metallic Alpha,0,Albedo Alpha,1)] _SmoothnessTextureChannel ("Smoothness texture channel", Float) = 0
		[Gamma] _Metallic ("Metallic", Range(0, 1)) = 0
		_MetallicGlossMap ("Metallic", 2D) = "white" {}
		[ToggleOff] _SpecularHighlights ("Specular Highlights", Float) = 1
		[ToggleOff] _GlossyReflections ("Glossy Reflections", Float) = 1
		_BumpScale ("Scale", Float) = 1
		_BumpMap ("Normal Map", 2D) = "bump" {}
		_Parallax ("Height Scale", Range(0.005, 0.08)) = 0.02
		_ParallaxMap ("Height Map", 2D) = "black" {}
		_OcclusionStrength ("Strength", Range(0, 1)) = 1
		_OcclusionMap ("Occlusion", 2D) = "white" {}
		_EmissionColor ("Color", Vector) = (0,0,0,1)
		_EmissionMap ("Emission", 2D) = "white" {}
		_DetailMask ("Detail Mask", 2D) = "white" {}
		_DetailAlbedoMap ("Detail Albedo x2", 2D) = "grey" {}
		_DetailNormalMapScale ("Scale", Float) = 1
		_DetailNormalMap ("Normal Map", 2D) = "bump" {}
		[Enum(UV0,0,UV1,1)] _UVSec ("UV Set for secondary textures", Float) = 0
		[HideInInspector] _Mode ("__mode", Float) = 0
		[HideInInspector] _SrcBlend ("__src", Float) = 1
		[HideInInspector] _DstBlend ("__dst", Float) = 0
		[HideInInspector] _ZWrite ("__zw", Float) = 1
		_Volume0 ("Volume0", 3D) = "black" {}
		_Volume1 ("Volume1", 3D) = "black" {}
		_Volume2 ("Volume2", 3D) = "black" {}
		_VolumeMask ("Volume Mask", 3D) = "white" {}
		_VolumeMin ("Volume min", Vector) = (0,0,0,1)
		_VolumeInvSize ("Volume Inv Size", Vector) = (1000001,1000001,1000001,1)
		_VolumeNormalOffset ("Volume Normal Offset", Range(0, 8)) = 0
		_SpecOcclusionParams ("Reflection occlusion parameters", Vector) = (10,-0.5,0.8,0)
		[HideInInspector] _BAKERY_2SIDED ("__2s", Float) = 2
		[Toggle(BAKERY_2SIDEDON)] _BAKERY_2SIDEDON ("Double-sided", Float) = 0
		[Toggle(BAKERY_VERTEXLM)] _BAKERY_VERTEXLM ("Enable vertex LM", Float) = 0
		[Toggle(BAKERY_VERTEXLMDIR)] _BAKERY_VERTEXLMDIR ("Enable directional vertex LM", Float) = 0
		[Toggle(BAKERY_VERTEXLMSH)] _BAKERY_VERTEXLMSH ("Enable SH vertex LM", Float) = 0
		[Toggle(BAKERY_VERTEXLMMASK)] _BAKERY_VERTEXLMMASK ("Enable shadowmask vertex LM", Float) = 0
		[Toggle(BAKERY_SH)] _BAKERY_SH ("Enable SH", Float) = 0
		[Toggle(BAKERY_SHNONLINEAR)] _BAKERY_SHNONLINEAR ("SH non-linear mode", Float) = 1
		[Toggle(BAKERY_RNM)] _BAKERY_RNM ("Enable RNM", Float) = 0
		[Toggle(BAKERY_MONOSH)] _BAKERY_MONOSH ("Enable MonoSH", Float) = 0
		[Toggle(BAKERY_LMSPEC)] _BAKERY_LMSPEC ("Enable Lightmap Specular", Float) = 0
		[Toggle(BAKERY_LMSPECOCCLUSION)] _BAKERY_LMSPECOCCLUSION ("Use Lightmap Specular as Reflection Occlusion", Float) = 0
		[Toggle(BAKERY_BICUBIC)] _BAKERY_BICUBIC ("Enable Bicubic Filter", Float) = 0
		[Toggle(BAKERY_PROBESHNONLINEAR)] _BAKERY_PROBESHNONLINEAR ("Use non-linear SH for light probes", Float) = 0
		[Toggle(BAKERY_VOLUME)] _BAKERY_VOLUME ("Use volumes", Float) = 0
		[Toggle(BAKERY_VOLROTATIONY)] _BAKERY_VOLROTATIONY ("Support baked volume rotation", Float) = 0
		[Toggle(BAKERY_VOLROTATION)] _BAKERY_VOLROTATION ("Support runtime volume rotation", Float) = 0
		[Toggle(BAKERY_VOLPUSHBYNORMAL)] _BAKERY_VOLPUSHBYNORMAL ("Offset volume by normal", Float) = 0
	}
	// Restored (Bakery's own shader is not in the build): Standard PBR as a surface shader, so baked Bakery lightmaps
	// (incl. directional), realtime lights and shadows work as in Unity's Standard. Objects without a lightmap
	// (Granny, Grandpa, doors, pickups) take their ambient light from the active global Bakery volume (L1 SH in three
	// RGBAHalf 3D textures: tex0.rgb = L0, tex1.rgb = L1x, tex2.rgb = L1y, (tex0.w, tex1.w, tex2.w) = L1z), evaluated
	// with Bakery's luma-based non-linear SH. BakeryRuntimeRestore.cs publishes the volume as _BakeryGVol*.
	SubShader {
		Tags { "RenderType"="Opaque" "PerformanceChecks"="False" }
		LOD 300
		Blend [_SrcBlend] [_DstBlend]
		ZWrite [_ZWrite]

		CGPROGRAM
		#pragma surface surf Bakery fullforwardshadows addshadow keepalpha
		#pragma target 3.0
		#pragma shader_feature _NORMALMAP
		#pragma shader_feature _ _ALPHATEST_ON _ALPHABLEND_ON _ALPHAPREMULTIPLY_ON
		#pragma shader_feature _EMISSION
		#pragma shader_feature _METALLICGLOSSMAP
		#pragma shader_feature _SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A
		#pragma shader_feature _SPECULARHIGHLIGHTS_OFF
		#pragma shader_feature _GLOSSYREFLECTIONS_OFF

		#include "UnityPBSLighting.cginc"

		sampler2D _MainTex;
		sampler2D _BumpMap;
		sampler2D _MetallicGlossMap;
		sampler2D _OcclusionMap;
		sampler2D _EmissionMap;
		half4 _Color;
		half _Cutoff;
		half _Glossiness;
		half _GlossMapScale;
		half _Metallic;
		half _BumpScale;
		half _OcclusionStrength;
		half4 _EmissionColor;

		sampler3D _BakeryGVol0;
		sampler3D _BakeryGVol1;
		sampler3D _BakeryGVol2;
		float4 _BakeryGVolMin;
		float4 _BakeryGVolInvSize;
		float _BakeryGVolOn;

		struct Input {
			float2 uv_MainTex;
		};

		float BakeryShEvaluateDiffuseL1Geomerics(float L0, float3 L1, float3 n)
		{
			float R0 = max(L0, 1e-5);
			float3 R1 = 0.5f * L1;
			float lenR1 = length(R1);
			float q = dot(R1 / max(lenR1, 1e-5), n) * 0.5 + 0.5;
			q = saturate(q);
			float p = 1.0f + 2.0f * lenR1 / R0;
			float a = (1.0f - lenR1 / R0) / (1.0f + lenR1 / R0);
			return R0 * (a + (1.0f - a) * (p + 1.0f) * pow(q, p));
		}

		// Matches the original compiled Bakery/Standard (uncompressed volume variant): per-channel non-linear L1 SH
		// with R1 = 0.5 * L1, evaluated in linear space and converted with pow(1/2.2) in gamma projects.
		float BakeryNonLinearSH(float L0, float3 L1, float3 n)
		{
			float3 R1 = 0.5 * L1;
			float lenR1 = length(R1);
			float q = dot(R1 / max(lenR1, 1e-6), n) * 0.5 + 0.5;
			float invL0 = 1.0 / max(L0, 1e-6);
			float p = 1.0 + 2.0 * lenR1 * invL0;
			float a = (1.0 - lenR1 * invL0) / (1.0 + lenR1 * invL0);
			return L0 * (a + (1.0 - a) * (p + 1.0) * pow(max(q, 1e-6), p));
		}

		half3 BakeryVolumeSH(float3 worldPos, float3 n)
		{
			float3 uvw = (worldPos - _BakeryGVolMin.xyz) * _BakeryGVolInvSize.xyz;
			float4 tex0 = tex3D(_BakeryGVol0, uvw);
			float4 tex1 = tex3D(_BakeryGVol1, uvw);
			float4 tex2 = tex3D(_BakeryGVol2, uvw);
			float3 sh;
			sh.r = BakeryNonLinearSH(tex0.r, float3(tex1.r, tex2.r, tex0.a), n);
			sh.g = BakeryNonLinearSH(tex0.g, float3(tex1.g, tex2.g, tex1.a), n);
			sh.b = BakeryNonLinearSH(tex0.b, float3(tex1.b, tex2.b, tex2.a), n);
			sh = max(sh, 0);
			#ifdef UNITY_COLORSPACE_GAMMA
				sh = pow(sh, 0.454545);
			#endif
			return sh;
		}

		inline half4 LightingBakery(SurfaceOutputStandard s, float3 viewDir, UnityGI gi)
		{
			return LightingStandard(s, viewDir, gi);
		}

		inline void LightingBakery_GI(SurfaceOutputStandard s, UnityGIInput data, inout UnityGI gi)
		{
			LightingStandard_GI(s, data, gi);
			#if !defined(LIGHTMAP_ON) && !defined(DYNAMICLIGHTMAP_ON)
				if (_BakeryGVolOn > 0.5)
				{
					gi.indirect.diffuse = BakeryVolumeSH(data.worldPos, s.Normal);
				}
			#endif
		}

		void surf(Input IN, inout SurfaceOutputStandard o)
		{
			half4 albedo = tex2D(_MainTex, IN.uv_MainTex);
			half4 c = albedo * _Color;
			#if defined(_ALPHATEST_ON)
				clip(c.a - _Cutoff);
			#endif
			o.Albedo = c.rgb;
			o.Alpha = c.a;
			#if defined(_METALLICGLOSSMAP)
				half4 mg = tex2D(_MetallicGlossMap, IN.uv_MainTex);
				o.Metallic = mg.r;
				#if defined(_SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A)
					o.Smoothness = albedo.a * _GlossMapScale;
				#else
					o.Smoothness = mg.a * _GlossMapScale;
				#endif
			#else
				o.Metallic = _Metallic;
				#if defined(_SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A)
					o.Smoothness = albedo.a * _GlossMapScale;
				#else
					o.Smoothness = _Glossiness;
				#endif
			#endif
			#if defined(_NORMALMAP)
				o.Normal = UnpackScaleNormal(tex2D(_BumpMap, IN.uv_MainTex), _BumpScale);
			#endif
			o.Occlusion = LerpOneTo(tex2D(_OcclusionMap, IN.uv_MainTex).g, _OcclusionStrength);
			#if defined(_EMISSION)
				o.Emission = tex2D(_EmissionMap, IN.uv_MainTex).rgb * _EmissionColor.rgb;
			#endif
		}
		ENDCG
	}
	Fallback "VertexLit"
	CustomEditor "StandardShaderGUI"
}

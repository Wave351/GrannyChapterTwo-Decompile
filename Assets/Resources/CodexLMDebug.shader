// Restoration test helper (not original game content): shows the raw decoded lightmap / lightmap UVs.
Shader "Hidden/CodexLMDebug"
{
	SubShader
	{
		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile _ LIGHTMAP_ON
			#pragma multi_compile _ DIRLIGHTMAP_COMBINED
			#include "UnityCG.cginc"
			float _CodexLMMode;
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 n : TEXCOORD1; };
			v2f vert(appdata_full v)
			{
				v2f o; o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = v.texcoord1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
				o.n = UnityObjectToWorldNormal(v.normal);
				return o;
			}
			fixed4 frag(v2f i) : SV_Target
			{
			#ifdef LIGHTMAP_ON
				if (_CodexLMMode > 2.5)
				{
				#ifdef DIRLIGHTMAP_COMBINED
					half4 d = UNITY_SAMPLE_TEX2D_SAMPLER(unity_LightmapInd, unity_Lightmap, i.uv);
					if (_CodexLMMode > 4.5) return fixed4(d.aaa, 1);
					if (_CodexLMMode > 3.5) return fixed4(d.rgb, 1);
					half hl = dot(normalize(i.n), d.xyz - 0.5) + 0.5;
					return fixed4(hl / max(1e-4h, d.w) * 0.5, d.w, 0, 1);
				#else
					return fixed4(1, 0, 1, 1);
				#endif
				}
				if (_CodexLMMode > 1.5) return fixed4(frac(i.uv * 64), 0, 1);
				half3 c = DecodeLightmap(UNITY_SAMPLE_TEX2D(unity_Lightmap, i.uv));
				return fixed4(c, 1);
			#else
				return fixed4(0, 0, 0.3, 1);
			#endif
			}
			ENDCG
		}
	}
}

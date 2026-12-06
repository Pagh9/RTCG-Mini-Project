Shader "Custom/DissolveGlowShader"
{
    Properties
    {
        [MainColor] _BaseColor("Base Color", Color) = (1, 1, 1, 1)
        [MainTexture] _BaseMap("Base Map", 2D) = "white" {}

        // Texture Dissolve
        _DissolveTex("Dissolve Texture", 2D) = "white" {}
        _DissolveAmount("Dissolve Amount", Range(0, 1)) = 0

        // FRESNEL
        [HDR] _FresnelColor("Fresnel Color", Color) = (0, 1, 1, 1)
        _FresnelExponent("Fresnel Exponent", Range(0.25, 8)) = 2
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;

                // FRESNEL: Mesh surface normal
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 dissolveUV : TEXCOORD1;

                // FRESNEL: World space normal and position
                float3 normalWS : TEXCOORD2;
                float3 positionWS : TEXCOORD3;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            TEXTURE2D(_DissolveTex);
            SAMPLER(sampler_DissolveTex);

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float4 _BaseMap_ST;
                float4 _DissolveTex_ST;
                float _DissolveAmount;

                // FRESNEL
                float4 _FresnelColor;
                float _FresnelExponent;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;

                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                OUT.dissolveUV = TRANSFORM_TEX(IN.uv, _DissolveTex);

                // FRESNEL: Transform into world space
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                OUT.positionWS = TransformObjectToWorld(IN.positionOS.xyz);

                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                // Original object texture
                half4 color = SAMPLE_TEXTURE2D(
                    _BaseMap, sampler_BaseMap, IN.uv
                ) * _BaseColor;

                // TEXTURE DISSOLVE
                float dissolve = SAMPLE_TEXTURE2D(
                    _DissolveTex, sampler_DissolveTex, IN.dissolveUV
                ).r;

                dissolve = dissolve * 0.999;
                float isVisible = dissolve - _DissolveAmount;

                clip(isVisible);

                // FRESNEL: Calculate normal and viewing direction
                float3 normal = normalize(IN.normalWS);
                float3 viewDir = GetWorldSpaceNormalizeViewDir(IN.positionWS);

                // FRESNEL: Calculate the Fresnel effect
                float fresnel = dot(normal, viewDir);
                fresnel = saturate(1.0 - fresnel);
                fresnel = pow(fresnel, _FresnelExponent);

                // FRESNEL: Apply colour
                float3 fresnelColor = fresnel * _FresnelColor.rgb;

                // Combine original texture with Fresnel
                color.rgb += fresnelColor;

                return color;
            }

            ENDHLSL
        }
    }
}
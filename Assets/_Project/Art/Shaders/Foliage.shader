// Leaves and bushes that react to the light of the scene and move in the wind.
Shader "ProjectOaza/Foliage"
{
    Properties
    {
        [MainTexture] _BaseMap("Texture", 2D) = "white" {}
        [MainColor] _BaseColor("Color", Color) = (1, 1, 1, 1)
        _Cutoff("Alpha Cutoff", Range(0, 1)) = 0.25
        _SunStrength("Sun Strength", Range(0, 2)) = 0.6
        _Wind("Wind Strength", Range(0, 1)) = 0.16
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "TransparentCutout" "Queue" = "AlphaTest" }
        Cull Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);

        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            half _Cutoff;
            half _SunStrength;
            float _Wind;
        CBUFFER_END

        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
            float2 uv : TEXCOORD0;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            float2 uv : TEXCOORD0;
            half3 light : TEXCOORD1;
            half3 normalWS : TEXCOORD2;
            float fog : TEXCOORD3;
        };

        // The wind grows with height, so bushes stay on the ground while treetops sway.
        float3 ToWindyWorld(float3 positionOS)
        {
            float3 p = TransformObjectToWorld(positionOS);
            float strength = _Wind * saturate(0.15 + p.y * 0.12);
            float slow = sin(_Time.y * 1.2 + p.x * 0.18 + p.z * 0.13);
            float fast = sin(_Time.y * 3.1 + p.x * 0.9 - p.z * 0.7 + p.y);
            p.xz += float2(1, 0.6) * (slow + fast * 0.35) * strength;
            return p;
        }

        Varyings Vert(Attributes input)
        {
            UNITY_SETUP_INSTANCE_ID(input);
            Varyings output = (Varyings)0;
            output.positionCS = TransformWorldToHClip(ToWindyWorld(input.positionOS.xyz));
            output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
            output.normalWS = TransformObjectToWorldNormal(input.normalOS);
            output.light = SampleSH(half3(0, 1, 0)) + _MainLightColor.rgb * _SunStrength;
            output.fog = ComputeFogFactor(output.positionCS.z);
            return output;
        }

        half4 SampleLeaf(float2 uv)
        {
            half4 color = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv) * _BaseColor;
            clip(color.a - _Cutoff);
            return color;
        }
        ENDHLSL

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing

            half4 Frag(Varyings input) : SV_Target
            {
                half3 color = SampleLeaf(input.uv).rgb * input.light;
                return half4(MixFog(color, input.fog), 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex ShadowVert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;

            Varyings ShadowVert(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                Varyings output = (Varyings)0;
                float3 position = ToWindyWorld(input.positionOS.xyz);
                float3 normal = TransformObjectToWorldNormal(input.normalOS);
                output.positionCS = ApplyShadowClamping(
                    TransformWorldToHClip(ApplyShadowBias(position, normal, _LightDirection)));
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                SampleLeaf(input.uv);
                return 0;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing

            half4 Frag(Varyings input) : SV_Target
            {
                SampleLeaf(input.uv);
                return input.positionCS.z;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing

            half4 Frag(Varyings input) : SV_Target
            {
                SampleLeaf(input.uv);
                return half4(normalize(input.normalWS), 0);
            }
            ENDHLSL
        }
    }
}

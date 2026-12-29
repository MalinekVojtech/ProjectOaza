// A single tongue of fire on a particle. The shape is torn by noise that runs upwards, so no two look alike.
// Vertex color: red = random seed of the particle, alpha = strength (1 = full flame, 0 = burned out).
Shader "ProjectOaza/Flame"
{
    Properties
    {
        [NoScaleOffset] _NoiseMap("Noise", 2D) = "gray" {}
        [HDR] _EdgeColor("Edge Color", Color) = (0.75, 0.09, 0.01, 1)
        [HDR] _MiddleColor("Middle Color", Color) = (1.7, 0.5, 0.05, 1)
        [HDR] _CoreColor("Core Color", Color) = (2.6, 1.5, 0.4, 1)
        _Speed("Rise Speed", Range(0, 4)) = 1.1
        _Tear("Tearing", Range(0, 2)) = 0.95
        _Sway("Sway", Range(0, 1)) = 0.4
        _Density("Density", Range(0, 1)) = 0.55
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent" }

        Pass
        {
            Name "Flame"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_NoiseMap);
            SAMPLER(sampler_NoiseMap);

            CBUFFER_START(UnityPerMaterial)
                half4 _EdgeColor;
                half4 _MiddleColor;
                half4 _CoreColor;
                float _Speed;
                half _Tear;
                half _Sway;
                half _Density;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color : COLOR;
                float4 uv : TEXCOORD0;
                float fog : TEXCOORD1;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.color = input.color;
                output.uv.xy = input.uv;
                output.uv.zw = input.uv * float2(0.75, 0.42)
                    + float2(input.color.r * 7.3, input.color.r * 3.7 - frac(_Time.y * _Speed * 0.5));
                output.fog = ComputeFogFactor(output.positionCS.z);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half height = input.uv.y;
                half3 noise = SAMPLE_TEXTURE2D(_NoiseMap, sampler_NoiseMap, input.uv.zw).rgb;
                // A second, slower layer bends the first one, which breaks the smooth outline into tongues.
                float2 bend = input.uv.zw * 0.55 + float2(0.37, 0.61) + (noise.rg - 0.5) * 0.12;
                half torn = SAMPLE_TEXTURE2D(_NoiseMap, sampler_NoiseMap, bend).g * 0.6h + noise.g * 0.4h;
                half side = (input.uv.x - 0.5h) * 2.0h + (noise.r - 0.5h) * _Sway * 2.0h * height;

                // A wide soft body, hottest at the bottom in the middle. The noise eats it more and more upwards.
                half width = lerp(0.95h, 0.4h, height);
                half body = saturate(1.0h - (side * side) / (width * width));
                half heat = body * (1.05h - height * 0.6h) * smoothstep(0.0h, 0.22h, height)
                    - smoothstep(0.2h, 0.8h, torn) * _Tear * (0.45h + height * 0.75h)
                    - (1.0h - input.color.a) * 0.9h;

                half border = saturate((1.0h - height) * 6.0h) * saturate((1.0h - abs(input.uv.x * 2.0h - 1.0h)) * 6.0h);
                half alpha = smoothstep(0.0h, 0.3h, heat) * border;
                half3 color = lerp(_EdgeColor.rgb, _MiddleColor.rgb, smoothstep(0.05h, 0.4h, heat));
                color = lerp(color, _CoreColor.rgb, smoothstep(0.4h, 0.95h, heat));

                color = lerp(unity_FogColor.rgb, color, ComputeFogIntensity(input.fog));
                return half4(color * alpha, alpha * _Density);
            }
            ENDHLSL
        }
    }
}

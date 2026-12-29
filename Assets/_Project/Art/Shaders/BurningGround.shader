// Ground under burning fuel: charred, with glowing cracks and an uneven edge. Lies flat just above the ground.
Shader "ProjectOaza/Burning Ground"
{
    Properties
    {
        [NoScaleOffset] _NoiseMap("Noise", 2D) = "gray" {}
        _CharColor("Char Color", Color) = (0.018, 0.014, 0.012, 1)
        [HDR] _EmberColor("Ember Color", Color) = (3.5, 0.75, 0.08, 1)
        _NoiseScale("Noise Scale", Range(0.05, 1)) = 0.22
        _Spread("Spread", Range(0, 1)) = 1
        _Heat("Heat", Range(0, 1)) = 1
        _Opacity("Opacity", Range(0, 1)) = 1
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent-50" }

        Pass
        {
            Name "BurningGround"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            Offset -1, -1

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_NoiseMap);
            SAMPLER(sampler_NoiseMap);

            CBUFFER_START(UnityPerMaterial)
                half4 _CharColor;
                half4 _EmberColor;
                float _NoiseScale;
                half _Spread;
                half _Heat;
                half _Opacity;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 ground : TEXCOORD1;
                float fog : TEXCOORD2;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(positionWS);
                output.uv = input.uv * 2.0 - 1.0;
                output.ground = positionWS.xz * _NoiseScale;
                output.fog = ComputeFogFactor(output.positionCS.z);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half3 noise = SAMPLE_TEXTURE2D(_NoiseMap, sampler_NoiseMap, input.ground).rgb;
                half drift = SAMPLE_TEXTURE2D(
                    _NoiseMap, sampler_NoiseMap, input.ground * 0.6 + _Time.y * float2(0.05, 0.03)).r;

                // The fuel reaches 0.8 of the quad, the rest is room for the uneven edge.
                half inside = _Spread * 0.9h - length(input.uv) + (noise.r - 0.5h) * 0.4h;
                inside = min(inside, (1.0h - length(input.uv)) * 1.5h);
                half burned = smoothstep(0.0h, 0.22h, inside);

                half cracks = 1.0h - abs(noise.g * 2.0h - 1.0h);
                cracks = pow(cracks, 7.0h) + noise.b * noise.b * 0.12h;
                half rim = smoothstep(0.0h, 0.06h, inside) * smoothstep(0.2h, 0.06h, inside) * 0.5h;
                half glow = (cracks * smoothstep(0.25h, 0.7h, drift) + rim * drift) * burned * _Heat;

                half alpha = burned * 0.9h * _Opacity;
                half fog = ComputeFogIntensity(input.fog);
                half3 color = lerp(unity_FogColor.rgb, _CharColor.rgb, fog) * alpha
                    + _EmberColor.rgb * glow * _Opacity * fog;
                return half4(color, alpha);
            }
            ENDHLSL
        }
    }
}

Shader "Custom/URP_Dissolve_Fixed"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (1,1,1,1)

        _DissolveAmount ("Dissolve Amount", Range(0,1)) = 0
        _NoiseScale ("Noise Scale", Float) = 5

        _EdgeColor ("Edge Color", Color) = (1,0.5,0,1)
        _EdgeWidth ("Edge Width", Float) = 0.05
        _EmissionStrength ("Emission Strength", Float) = 2

        _Alpha ("Alpha", Range(0,1)) = 1
        [Toggle] _UseTransparency ("Use Transparency", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline"="UniversalRenderPipeline"
            "Queue"="Transparent"
            "RenderType"="Transparent"
        }

        Pass
        {
            Name "Forward"
            Tags { "LightMode"="UniversalForward" }

            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 worldPos : TEXCOORD0;
            };

            float4 _BaseColor;
            float _DissolveAmount;
            float _NoiseScale;

            float4 _EdgeColor;
            float _EdgeWidth;
            float _EmissionStrength;

            float _Alpha;
            float _UseTransparency;

            float hash(float3 p)
            {
                p = frac(p * 0.3183099 + 0.1);
                p *= 17.0;
                return frac(p.x * p.y * p.z * (p.x + p.y + p.z));
            }

            Varyings vert (Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.worldPos = TransformObjectToWorld(IN.positionOS.xyz);
                return OUT;
            }

            half4 frag (Varyings IN) : SV_Target
            {
                float noise = hash(IN.worldPos * _NoiseScale);

                clip(noise - _DissolveAmount);

                float edge = smoothstep(_DissolveAmount - _EdgeWidth,
                                        _DissolveAmount,
                                        noise);

                float3 emission = edge * _EdgeColor.rgb * _EmissionStrength;

                float alpha = _BaseColor.a * _Alpha;

                return float4(_BaseColor.rgb + emission, alpha);
            }

            ENDHLSL
        }
    }
}
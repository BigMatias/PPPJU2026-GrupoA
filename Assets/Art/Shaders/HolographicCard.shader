Shader "Custom/HolographicCard"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _HoloIntensity ("Holo Intensity", Range(0, 1)) = 0.0
        _TiltOffset ("Tilt Offset", Vector) = (0, 0, 0, 0)
        _Speed ("Rainbow Speed", Float) = 0.5
        _Scale ("Pattern Scale", Float) = 6.0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float _HoloIntensity;
                float4 _TiltOffset;
                float _Speed;
                float _Scale;
            CBUFFER_END

            float3 HueToRGB(float h)
            {
                h = frac(h);
                float r = abs(h * 6.0 - 3.0) - 1.0;
                float g = 2.0 - abs(h * 6.0 - 2.0);
                float b = 2.0 - abs(h * 6.0 - 4.0);
                return saturate(float3(r, g, b));
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;
                OUT.color = IN.color * _Color;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                half4 texColor = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv) * IN.color;

                // Onda diagonal que reacciona al tiempo y a la posición del mouse (_TiltOffset)
                float2 shiftedUV = IN.uv + _TiltOffset.xy;
                float wave = sin((shiftedUV.x + shiftedUV.y) * _Scale + _Time.y * _Speed) * 0.5 + 0.5;
                float wave2 = cos((shiftedUV.x - shiftedUV.y) * (_Scale * 1.5) - _Time.y * _Speed) * 0.5 + 0.5;

                // Color arcoíris
                float hue = frac((shiftedUV.x * 0.7 + shiftedUV.y * 0.5) + wave * 0.35 + _Time.y * 0.15);
                float3 rainbow = HueToRGB(hue);

                // Destello especular tipo foil/holograma
                float sparkle = smoothstep(0.45, 0.95, wave * wave2);
                float3 holoEffect = rainbow * (0.4 + sparkle * 1.2);

                // Mezcla el color original de la carta con el brillo holográfico
                texColor.rgb += holoEffect * _HoloIntensity * texColor.a;

                return texColor;
            }
            ENDHLSL
        }
    }
}

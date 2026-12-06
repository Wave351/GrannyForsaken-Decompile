// Restored from the shipped DX11 bytecode (Granny Forsaken 1.6.5, PSX Shader Kit).
// Disassembled with D3DDisassemble and ported back to HLSL; logic matches instruction-for-instruction.
Shader "Hidden/PSX-PostProcess"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
    }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            sampler2D _MainTex;
            float3 _ColorResolution;
            float3 _DitherResolution;
            float _HighResDitherMatrix; // 0 = 2x2, 0.5 = 4x4 Bayer, 1 = 4x4 PS1 pattern
            float _DitheringScale;

            static const int PS1DitherMatrix[16] =
            {
                -4,  0, -3,  1,
                 2, -2,  3, -1,
                -3,  1, -4,  0,
                 3, -1,  2, -2
            };

            static const int BayerMatrix4x4[16] =
            {
                 0,  8,  2, 10,
                12,  4, 14,  6,
                 3, 11,  1,  9,
                15,  7, 13,  5
            };

            float DitherValue(float2 screenPos)
            {
                uint2 p = (uint2)floor(screenPos * _DitheringScale);
                uint index4 = (p.x % 4) + (p.y % 4) * 4;
                uint index2 = (p.x % 2) + (p.y % 2) * 2;

                float dither2x2 = index2 < 1 ? 0.0 : (float)(4 - (int)index2) * 0.25;
                float dither4x4 = (float)BayerMatrix4x4[index4] * 0.0625;
                float ditherPS1 = (float)PS1DitherMatrix[index4] * 0.125;

                float highRes = _HighResDitherMatrix > 0.75 ? ditherPS1 : dither4x4;
                return _HighResDitherMatrix > 0.25 ? highRes : dither2x2;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float dither = DitherValue(i.vertex.xy);
                float3 ditherStep = 1.0 / max(_DitherResolution, 1.0);
                float3 colorStep = 1.0 / max(_ColorResolution, 1.0);

                float4 col = tex2D(_MainTex, i.uv);

                // 1) Reduce to _ColorResolution levels, rounding to the nearest level.
                float3 colorLevels = col.rgb / colorStep;
                bool3 roundUp = (fmod(col.rgb, colorStep) / colorStep - 0.001) > 0.5;
                float3 quantized = roundUp ? floor(colorLevels) * colorStep + colorStep
                                           : floor(colorLevels) * colorStep;

                // 2) Dither down to _DitherResolution levels.
                float3 remainder = fmod(quantized, ditherStep) + ditherStep * dither;
                remainder = floor(remainder / ditherStep) * ditherStep;
                col.rgb = floor(quantized / ditherStep) * ditherStep + remainder;
                return col;
            }
            ENDCG
        }
    }
}

// Restored from the shipped DX11 bytecode (Granny Forsaken 1.6.5, PSX Shader Kit).
// Disassembled with D3DDisassemble and ported back to HLSL; logic matches instruction-for-instruction.
Shader "Hidden/PSX-PostProcess-Accurate"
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
            float _DitheringScale;

            // The PS1 GPU's 4x4 dither pattern, added to 8-bit values before truncating to 5 bits.
            static const int PS1DitherMatrix[16] =
            {
                -4,  0, -3,  1,
                 2, -2,  3, -1,
                -3,  1, -4,  0,
                 3, -1,  2, -2
            };

            fixed4 frag (v2f i) : SV_Target
            {
                int2 cell = (int2)floor(i.vertex.xy * _DitheringScale) % 4;
                float dither = (float)PS1DitherMatrix[cell.y * 4 + cell.x];

                float4 col = tex2D(_MainTex, i.uv);
                // 24-bit -> 15-bit: dither in 8-bit space, then drop the low 3 bits.
                int4 col5 = (int4)(round(col * 255.0) + dither) >> 3;
                return (float4)col5 * (1.0 / 31.0);
            }
            ENDCG
        }
    }
}

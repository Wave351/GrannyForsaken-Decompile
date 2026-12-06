// Restored from the shipped DX11 bytecode (Granny Forsaken 1.6.5, PSX Shader Kit).
// Disassembled with D3DDisassemble and ported back to HLSL; logic matches instruction-for-instruction.
Shader "Hidden/PSX-Pixelation"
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
            float _PixelationFactor;

            fixed4 frag (v2f i) : SV_Target
            {
                // Snap UVs to a grid of (_PixelationFactor * screen size) cells.
                float2 resolution = _PixelationFactor * _ScreenParams.xy;
                float2 uv = floor(resolution * i.uv) / resolution;
                // Zero gradients: always sample the top mip, like the original (sample_d with 0 derivatives).
                return tex2Dgrad(_MainTex, uv, float2(0, 0), float2(0, 0));
            }
            ENDCG
        }
    }
}

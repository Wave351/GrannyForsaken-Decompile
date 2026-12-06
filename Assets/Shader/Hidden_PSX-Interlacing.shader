// Restored from the shipped DX11 bytecode (Granny Forsaken 1.6.5, PSX Shader Kit).
// Disassembled with D3DDisassemble and ported back to HLSL; logic matches instruction-for-instruction.
Shader "Hidden/PSX-Interlacing"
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
            sampler2D _PreviousFrame;
            float _InterlacedFrameIndex;
            float _InterlacingSize;

            fixed4 frag (v2f i) : SV_Target
            {
                // Which band of _InterlacingSize rows this pixel is in, and whether that band is odd or even.
                float band = floor(trunc(i.vertex.y) / _InterlacingSize);
                float isOldField = (fmod(band, 2.0) == round(_InterlacedFrameIndex)) ? 1.0 : 0.0;

                fixed4 current = tex2D(_MainTex, i.uv);
                fixed4 previous = tex2D(_PreviousFrame, i.uv);
                // Rows of the field that is not refreshed this frame keep last frame's image.
                return lerp(current, previous, isOldField);
            }
            ENDCG
        }
    }
}

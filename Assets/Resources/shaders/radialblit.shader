// Restored from the shipped DX11 bytecode (Granny Forsaken 1.6.5).
// Disassembled with D3DDisassemble and ported back to HLSL.
// Radial wipe: pixels whose angle (clockwise from +Y around the centre) is past _Angle show
// _MainTex, the rest show _FillTex. Colour is un-premultiplied.
Shader "Hidden/RadialBlit"
{
    Properties
    {
        _Angle ("Angle", Float) = 0
        _MainTex ("Base (RGB)", 2D) = "white" {}
        _FillTex ("Base (RGB)", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "Queue"="Transparent" }

        Pass
        {
            Name "Mask"
            Tags { "Queue"="Transparent" }
            ZTest LEqual ZWrite Off Cull Off
            Blend SrcAlpha OneMinusSrcAlpha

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
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            sampler2D _MainTex;
            sampler2D _FillTex;
            float _Angle;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 p = i.uv - 0.5;
                float angle = atan2(p.x, p.y);
                fixed4 c;
                if (_Angle < angle)
                {
                    c = tex2D(_MainTex, i.uv);
                }
                else
                {
                    c = tex2D(_FillTex, i.uv);
                }
                return fixed4(c.rgb / c.a, c.a);
            }
            ENDCG
        }
    }
}

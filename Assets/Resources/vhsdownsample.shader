// Restored from the shipped DX11 bytecode (Granny Forsaken 1.6.5, VHS post-processing effect).
// Disassembled with D3DDisassemble and ported back to HLSL. Used by VHSRenderer (Post Processing v2).
Shader "Hidden/VHSDownsample"
{
    HLSLINCLUDE
        #include "Packages/com.unity.postprocessing/PostProcessing/Shaders/StdLib.hlsl"

        TEXTURE2D_SAMPLER2D(_MainTex, sampler_MainTex);
    ENDHLSL

    SubShader
    {
        Cull Off ZWrite Off ZTest Always

        // Pass 0: 4-tap wide horizontal downsample, plus the stripe noise
        Pass
        {
            HLSLPROGRAM
                #pragma vertex VertDefault
                #pragma fragment Frag

                TEXTURE2D(_Noise);
                float4 _MainTex_TexelSize;
                float _NoiseOpacity;

                float4 Frag(VaryingsDefault i) : SV_Target
                {
                    float2 t = _MainTex_TexelSize.xy;
                    float4 col = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.texcoord + t * float2( 2.0,  1.0));
                    col += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.texcoord + t * float2(-2.0,  1.0));
                    col += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.texcoord + t * float2( 2.0, -1.0));
                    col += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.texcoord + t * float2(-2.0, -1.0));
                    col *= 0.25;

                    float noise = SAMPLE_TEXTURE2D(_Noise, sampler_MainTex, i.texcoord).r;
                    col.rgb += noise * _NoiseOpacity;
                    return col;
                }
            ENDHLSL
        }

        // Pass 1: upsample, alpha-blended over the larger level
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
                #pragma vertex VertDefault
                #pragma fragment Frag

                float _UpsampleBlend;

                float4 Frag(VaryingsDefault i) : SV_Target
                {
                    return float4(SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.texcoord).rgb, _UpsampleBlend);
                }
            ENDHLSL
        }
    }
}

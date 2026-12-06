// Restored from the shipped DX11 bytecode (Granny Forsaken 1.6.5, VHS post-processing effect).
// Disassembled with D3DDisassemble and ported back to HLSL. Used by VHSRenderer (Post Processing v2).
Shader "Hidden/VHSNoiseGen"
{
    HLSLINCLUDE
        #include "Packages/com.unity.postprocessing/PostProcessing/Shaders/StdLib.hlsl"
    ENDHLSL

    SubShader
    {
        Cull Off ZWrite Off ZTest Always

        // Pass 0: stripe + speck noise mask (R8 target)
        Pass
        {
            HLSLPROGRAM
                #pragma vertex VertDefault
                #pragma fragment Frag

                TEXTURE2D_SAMPLER2D(_HorizontalNoise, sampler_HorizontalNoise);
                TEXTURE2D_SAMPLER2D(_SpeckNoise, sampler_SpeckNoise);
                float _HorizontalNoisePos;
                float _HorizontalNoisePower;
                float4 _SpeckNoiseScaleOffset;

                float Frag(VaryingsDefault i) : SV_Target
                {
                    float stripe = SAMPLE_TEXTURE2D(_HorizontalNoise, sampler_HorizontalNoise, float2(_HorizontalNoisePos, i.texcoord.y)).r;
                    stripe = 1.0 - stripe;
                    stripe = pow(saturate(stripe * stripe), _HorizontalNoisePower);

                    float2 speckUV = (i.texcoord - _SpeckNoiseScaleOffset.zw) * _SpeckNoiseScaleOffset.xy;
                    float speck = SAMPLE_TEXTURE2D(_SpeckNoise, sampler_SpeckNoise, speckUV).r;
                    return stripe < speck ? 1.0 : 0.0;
                }
            ENDHLSL
        }

        // Pass 1: horizontal smear with exponential falloff
        Pass
        {
            HLSLPROGRAM
                #pragma vertex VertDefault
                #pragma fragment Frag

                TEXTURE2D_SAMPLER2D(_MainTex, sampler_MainTex);
                float4 _MainTex_TexelSize;
                float4 _SmearOffsetAttenuation; // x = offset in texels, y = attenuation

                float Frag(VaryingsDefault i) : SV_Target
                {
                    float offset = _MainTex_TexelSize.x * _SmearOffsetAttenuation.x;
                    float acc = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.texcoord).r;
                    acc += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.texcoord - float2(offset * 1.0, 0.0)).r * exp(-1.0 * _SmearOffsetAttenuation.y);
                    acc += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.texcoord - float2(offset * 2.0, 0.0)).r * exp(-2.0 * _SmearOffsetAttenuation.y);
                    acc += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.texcoord - float2(offset * 3.0, 0.0)).r * exp(-3.0 * _SmearOffsetAttenuation.y);
                    acc += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.texcoord - float2(offset * 4.0, 0.0)).r * exp(-4.0 * _SmearOffsetAttenuation.y);
                    return acc;
                }
            ENDHLSL
        }
    }
}

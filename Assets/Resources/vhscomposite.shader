// Restored from the shipped DX11 bytecode (Granny Forsaken 1.6.5, VHS post-processing effect).
// Disassembled with D3DDisassemble and ported back to HLSL. Used by VHSRenderer (Post Processing v2).
Shader "Hidden/VHSComposite"
{
    HLSLINCLUDE
        #include "Packages/com.unity.postprocessing/PostProcessing/Shaders/StdLib.hlsl"

        TEXTURE2D_SAMPLER2D(_MainTex, sampler_MainTex);
        TEXTURE2D_SAMPLER2D(_SlightBlurredTex, sampler_SlightBlurredTex);
        TEXTURE2D_SAMPLER2D(_BlurredTex, sampler_BlurredTex);
        TEXTURE2D_SAMPLER2D(_Grain, sampler_Grain);
        TEXTURE2D(_Noise);

        float _NoiseOpacity;
        float _ColorBleedIntensity;
        float _EdgeIntensity;
        float _EdgeDistance;
        float _GrainIntensity;
        float4 _GrainScaleOffset;

        // Studio-swing BT.601 conversion, with the original's constants.
        float3 RGBToYUV(float3 c)
        {
            float y = 0.257 * c.r + 0.50412 * c.g + 0.0979 * c.b + 0.0625;
            float u = -0.14822 * c.r - 0.29 * c.g + 0.43921 * c.b + 0.5;
            float v = 0.43921 * c.r - 0.3678 * c.g - 0.07142 * c.b + 0.5;
            return float3(y, u, v);
        }

        float3 YUVToRGB(float3 yuv)
        {
            yuv -= float3(0.0625, 0.5, 0.5);
            return float3(
                1.164 * yuv.x + 1.596 * yuv.z,
                1.164 * yuv.x - 0.392 * yuv.y - 0.813 * yuv.z,
                1.164 * yuv.x + 2.017 * yuv.y);
        }

        float4 Frag(VaryingsDefault i) : SV_Target
        {
            // Grain: chroma from one tap, luma multiplier from a 4x finer tap.
            float2 grainUV = (i.texcoord - _GrainScaleOffset.zw) * _GrainScaleOffset.xy;
            float3 grain = SAMPLE_TEXTURE2D(_Grain, sampler_Grain, grainUV).rgb;
            float grainFine = SAMPLE_TEXTURE2D(_Grain, sampler_Grain, grainUV * 4.0 - 0.5).g;
            float lumaGrain = (grainFine - 0.5) * _GrainIntensity * 0.5 + 1.0;
            float2 chromaGrain = (RGBToYUV(grain).yz - 0.5) * _GrainIntensity;

            float4 src = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.texcoord);
            float noise = SAMPLE_TEXTURE2D(_Noise, sampler_MainTex, i.texcoord).r;
            float3 col = src.rgb + noise * _NoiseOpacity;

            // Edge enhancement: high-pass against a slightly blurred, shifted copy.
            float3 slight = SAMPLE_TEXTURE2D(_SlightBlurredTex, sampler_SlightBlurredTex, i.texcoord - float2(_EdgeDistance, 0.0)).rgb;
            float3 edge = (col + 0.5) - slight;
            col += (edge - 0.5) * _EdgeIntensity;

            // Colour bleeding: chroma comes partly from the heavily blurred image.
            float3 yuv = RGBToYUV(col);
            float3 blurred = SAMPLE_TEXTURE2D(_BlurredTex, sampler_BlurredTex, i.texcoord).rgb;
            yuv.yz = lerp(yuv.yz, RGBToYUV(blurred).yz, _ColorBleedIntensity);

            yuv.yz += chromaGrain * yuv.x;
            yuv.x *= lumaGrain;

            return float4(YUVToRGB(yuv), src.a);
        }
    ENDHLSL

    SubShader
    {
        Cull Off ZWrite Off ZTest Always

        Pass
        {
            HLSLPROGRAM
                #pragma vertex VertDefault
                #pragma fragment Frag
            ENDHLSL
        }
    }
}

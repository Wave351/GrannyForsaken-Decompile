using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public sealed class VHSRenderer : PostProcessEffectRenderer<VHS>
{
	private class VHSState
	{
		public float horizontalNoisePos;
	}

	private RenderTexture[] blurPyramid;

	private RenderTexture noiseBuffer;

	private RenderTexture noiseBuffer2;

	private Texture2D _grainTex;

	private Texture2D _horizontalNoiseTex;

	private Texture2D _speckNoiseTex;

	private Shader _shader_downsample;

	private Shader _shader_noiseGen;

	private Shader _shader_composite;

	private static Dictionary<Camera, VHSState> cameraStates = new Dictionary<Camera, VHSState>();

	private Texture2D grainTex
	{
		get
		{
			if (_grainTex == null)
			{
				_grainTex = (Texture2D)Resources.Load("vhsGrain", typeof(Texture2D));
			}
			return _grainTex;
		}
	}

	private Texture2D horizontalNoiseTex
	{
		get
		{
			if (_horizontalNoiseTex == null)
			{
				_horizontalNoiseTex = (Texture2D)Resources.Load("horizontalNoise", typeof(Texture2D));
			}
			return _horizontalNoiseTex;
		}
	}

	private Texture2D speckNoiseTex
	{
		get
		{
			if (_speckNoiseTex == null)
			{
				_speckNoiseTex = (Texture2D)Resources.Load("speckNoise", typeof(Texture2D));
			}
			return _speckNoiseTex;
		}
	}

	private Shader shader_downsample
	{
		get
		{
			if (_shader_downsample == null)
			{
				_shader_downsample = Shader.Find("Hidden/VHSDownsample");
			}
			return _shader_downsample;
		}
	}

	private Shader shader_noiseGen
	{
		get
		{
			if (_shader_noiseGen == null)
			{
				_shader_noiseGen = Shader.Find("Hidden/VHSNoiseGen");
			}
			return _shader_noiseGen;
		}
	}

	private Shader shader_composite
	{
		get
		{
			if (_shader_composite == null)
			{
				_shader_composite = Shader.Find("Hidden/VHSComposite");
			}
			return _shader_composite;
		}
	}

	private void AllocateTempRT(ref RenderTexture tex, int width, int height, RenderTextureFormat format)
	{
		if (tex != null && (tex.width != width || tex.height != height))
		{
			RenderTexture.ReleaseTemporary(tex);
			tex = null;
		}
		if (tex == null)
		{
			tex = RenderTexture.GetTemporary(width, height, 0, format);
		}
	}

	public override void Render(PostProcessRenderContext context)
	{
		VHSState state;
		if (!cameraStates.TryGetValue(context.camera, out state))
		{
			state = new VHSState();
			cameraStates.Add(context.camera, state);
		}
		state.horizontalNoisePos += Time.deltaTime * 0.004f;
		if (Random.value < 0.01f)
		{
			state.horizontalNoisePos += Random.value;
		}
		state.horizontalNoisePos = Mathf.Clamp01(state.horizontalNoisePos - Mathf.Floor(state.horizontalNoisePos));
		int noiseWidth = Mathf.Min(640, Mathf.RoundToInt((float)context.width * 0.5f));
		int noiseHeight = Mathf.Min(480, Mathf.RoundToInt((float)context.height * 0.5f));
		AllocateTempRT(ref noiseBuffer, noiseWidth, noiseHeight, RenderTextureFormat.R8);
		AllocateTempRT(ref noiseBuffer2, noiseWidth, noiseHeight, RenderTextureFormat.R8);
		PropertySheet noiseSheet = context.propertySheets.Get(shader_noiseGen);
		noiseSheet.properties.SetTexture("_HorizontalNoise", horizontalNoiseTex);
		noiseSheet.properties.SetFloat("_HorizontalNoisePos", state.horizontalNoisePos);
		noiseSheet.properties.SetFloat("_HorizontalNoisePower", base.settings.stripeNoiseDensity.value * base.settings.stripeNoiseDensity.value);
		noiseSheet.properties.SetTexture("_SpeckNoise", speckNoiseTex);
		noiseSheet.properties.SetVector("_SpeckNoiseScaleOffset", new Vector4((float)noiseWidth / (float)speckNoiseTex.width, (float)noiseHeight / (float)speckNoiseTex.height, Random.value, Random.value));
		context.command.BlitFullscreenTriangle(Texture2D.blackTexture, noiseBuffer, noiseSheet, 0);
		noiseSheet.properties.SetVector("_SmearOffsetAttenuation", new Vector4(1f, 0.2f, 0f, 0f));
		context.command.BlitFullscreenTriangle(noiseBuffer, noiseBuffer2, noiseSheet, 1);
		noiseSheet.properties.SetVector("_SmearOffsetAttenuation", new Vector4(5f, 0.8f, 0f, 0f));
		context.command.BlitFullscreenTriangle(noiseBuffer2, noiseBuffer, noiseSheet, 1);
		if (blurPyramid == null || blurPyramid.Length != base.settings.colorBleedIterations.value)
		{
			blurPyramid = new RenderTexture[base.settings.colorBleedIterations.value];
		}
		int width = context.width / 2;
		int height = context.height / 2;
		PropertySheet downsampleSheet = context.propertySheets.Get(shader_downsample);
		for (int i = 0; i < base.settings.colorBleedIterations.value; i++)
		{
			width /= 2;
			height /= 2;
			if (blurPyramid[i] != null && (blurPyramid[i].width != width || blurPyramid[i].height != height))
			{
				RenderTexture.ReleaseTemporary(blurPyramid[i]);
				blurPyramid[i] = null;
			}
			if (blurPyramid[i] == null)
			{
				blurPyramid[i] = RenderTexture.GetTemporary(width, height, 0, context.sourceFormat);
			}
			downsampleSheet.properties.SetTexture("_Noise", (i == 0) ? ((Texture)noiseBuffer) : ((Texture)Texture2D.blackTexture));
			if (i == 0)
			{
				downsampleSheet.properties.SetFloat("_NoiseOpacity", base.settings.stripeNoiseOpacity.value);
				context.command.BlitFullscreenTriangle(context.source, blurPyramid[i], downsampleSheet, 0);
			}
			else
			{
				context.command.BlitFullscreenTriangle(blurPyramid[i - 1], blurPyramid[i], downsampleSheet, 0);
			}
		}
		for (int j = base.settings.colorBleedIterations.value - 1; j > 1; j--)
		{
			downsampleSheet.properties.SetFloat("_UpsampleBlend", 0.6f);
			context.command.BlitFullscreenTriangle(blurPyramid[j], blurPyramid[j - 1], downsampleSheet, 1);
		}
		PropertySheet compositeSheet = context.propertySheets.Get(shader_composite);
		compositeSheet.properties.SetFloat("_ColorBleedIntensity", base.settings.colorBleedingIntensity.value);
		compositeSheet.properties.SetTexture("_Grain", grainTex);
		compositeSheet.properties.SetFloat("_GrainIntensity", base.settings.grainIntensity.value);
		compositeSheet.properties.SetVector("_GrainScaleOffset", new Vector4(base.settings.grainScale.value * 0.6f, base.settings.grainScale.value, Random.value, Random.value));
		compositeSheet.properties.SetTexture("_Noise", noiseBuffer);
		compositeSheet.properties.SetFloat("_NoiseOpacity", base.settings.stripeNoiseOpacity.value);
		compositeSheet.properties.SetFloat("_EdgeIntensity", base.settings.edgeIntensity.value);
		compositeSheet.properties.SetFloat("_EdgeDistance", base.settings.edgeDistance.value);
		compositeSheet.properties.SetTexture("_SlightBlurredTex", blurPyramid[0]);
		compositeSheet.properties.SetTexture("_BlurredTex", blurPyramid[1]);
		context.command.BlitFullscreenTriangle(context.source, context.destination, compositeSheet, 0);
	}
}

using System;
using UnityEngine;

// Restoration helper, not part of the original game.
// AssetRipper cannot rebuild a scene's LightingDataAsset (it is editor-only), so the original baked
// lighting was lost: the lightmap textures and LightProbes were exported, but nothing said which
// renderer uses which lightmap. That assignment was read from the shipped build's scenes and
// stored here by Assets/Editor/RestoreBakedLighting.cs. It is applied before any other script runs.
// The ambient light is deliberately left to the scene: it is Flat mode, which Unity derives from the
// ambient colour at runtime, so the near-black probe stored in the shipped build was never used.
// (FlashlightMode's "Darker" option relies on that: it blacks out the ambient colour.)
[DefaultExecutionOrder(-32000)]
public class BakedLightmapData : MonoBehaviour
{
	[Serializable]
	public struct RendererLightmap
	{
		public Renderer renderer;
		public int lightmapIndex;
		public Vector4 lightmapScaleOffset;
	}

	public LightmapsMode lightmapsMode = LightmapsMode.NonDirectional;
	public Texture2D[] lightmapColor = new Texture2D[0];
	public Texture2D[] lightmapDir = new Texture2D[0];
	public LightProbes lightProbes;
	public RendererLightmap[] renderers = new RendererLightmap[0];

	private void Awake()
	{
		LightmapData[] maps = new LightmapData[lightmapColor.Length];
		for (int i = 0; i < maps.Length; i++)
		{
			maps[i] = new LightmapData
			{
				lightmapColor = lightmapColor[i],
				lightmapDir = (i < lightmapDir.Length) ? lightmapDir[i] : null
			};
		}
		LightmapSettings.lightmapsMode = lightmapsMode;
		LightmapSettings.lightmaps = maps;
		if (lightProbes != null)
		{
			LightmapSettings.lightProbes = lightProbes;
		}
		for (int i = 0; i < renderers.Length; i++)
		{
			Renderer r = renderers[i].renderer;
			if (r != null)
			{
				r.lightmapIndex = renderers[i].lightmapIndex;
				r.lightmapScaleOffset = renderers[i].lightmapScaleOffset;
			}
		}
	}
}

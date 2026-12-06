using System.Collections.Generic;
using UnityEngine;

public class ItemEmission : MonoBehaviour
{
	private class SavedMat
	{
		public Material mat;

		public string colorPropName;

		public bool hadColor;

		public Color color;

		public bool hadEmissionColor;

		public Color emissionColor;

		public Texture emissionMap;

		public string[] shaderKeywords;

		public MaterialGlobalIlluminationFlags giFlags;
	}

	private readonly List<SavedMat> _saved = new List<SavedMat>();

	private void Start()
	{
		if (PlayerPrefs.GetInt("Darker", 0) == 0)
		{
			// The original destroys the component here but still runs the rest of Start this frame.
			Object.Destroy(this);
		}
		Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
		for (int i = 0; i < renderers.Length; i++)
		{
			Material[] materials = renderers[i].materials;
			for (int j = 0; j < materials.Length; j++)
			{
				Material mat = materials[j];
				if (mat == null)
				{
					continue;
				}
				SavedMat saved = new SavedMat();
				saved.mat = mat;
				if (mat.HasProperty("_Color"))
				{
					saved.colorPropName = "_Color";
					saved.hadColor = true;
					saved.color = mat.GetColor("_Color");
				}
				else if (mat.HasProperty("_BaseColor"))
				{
					saved.colorPropName = "_BaseColor";
					saved.hadColor = true;
					saved.color = mat.GetColor("_BaseColor");
				}
				else
				{
					saved.hadColor = false;
				}
				saved.hadEmissionColor = mat.HasProperty("_EmissionColor");
				saved.emissionColor = saved.hadEmissionColor ? mat.GetColor("_EmissionColor") : Color.black;
				saved.emissionMap = mat.HasProperty("_EmissionMap") ? mat.GetTexture("_EmissionMap") : null;
				saved.shaderKeywords = mat.shaderKeywords;
				saved.giFlags = mat.globalIlluminationFlags;
				_saved.Add(saved);
				if (mat.HasProperty("_EmissionColor"))
				{
					mat.SetVector("_EmissionColor", (mat.name == "GrannyPainting") ? saved.color : Color.white);
				}
				if (!string.IsNullOrEmpty(saved.colorPropName))
				{
					mat.SetVector(saved.colorPropName, Color.white);
				}
				Texture mainTex = null;
				if (mat.HasProperty("_MainTex"))
				{
					mainTex = mat.GetTexture("_MainTex");
				}
				else if (mat.HasProperty("_BaseMap"))
				{
					mainTex = mat.GetTexture("_BaseMap");
				}
				if (mainTex != null && mat.HasProperty("_EmissionMap"))
				{
					mat.SetTexture("_EmissionMap", mainTex);
				}
				mat.EnableKeyword("_EMISSION");
				mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
			}
		}
	}

	private void OnDestroy()
	{
		RestoreSaved();
	}

	private void OnDisable()
	{
		RestoreSaved();
	}

	private void RestoreSaved()
	{
		for (int i = 0; i < _saved.Count; i++)
		{
			SavedMat saved = _saved[i];
			Material mat = saved.mat;
			if (mat == null)
			{
				continue;
			}
			if (saved.hadColor && !string.IsNullOrEmpty(saved.colorPropName))
			{
				mat.SetVector(saved.colorPropName, saved.color);
			}
			if (saved.hadEmissionColor)
			{
				mat.SetVector("_EmissionColor", saved.emissionColor);
			}
			if (saved.emissionMap != null && mat.HasProperty("_EmissionMap"))
			{
				mat.SetTexture("_EmissionMap", saved.emissionMap);
			}
			if (saved.shaderKeywords != null)
			{
				mat.shaderKeywords = saved.shaderKeywords;
			}
			mat.globalIlluminationFlags = saved.giFlags;
		}
		_saved.Clear();
	}
}

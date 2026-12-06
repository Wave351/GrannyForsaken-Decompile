using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class FlashlightMode : MonoBehaviour
{
	private class RendererState
	{
		public Renderer renderer;

		public int lightmapIndex;

		public Vector4 lightmapScaleOffset;

		public LightProbeUsage lightProbeUsage;

		public ReflectionProbeUsage reflectionProbeUsage;
	}

	private class SavedMaterialData
	{
		public string colorPropName;

		public bool hadColor;

		public Color color;

		public bool hadMetallic;

		public float metallic;

		public bool hadGlossiness;

		public float glossiness;

		public bool hadSmoothness;

		public float smoothness;

		public bool hadEmissionColor;

		public Color emissionColor;

		public Texture emissionMap;

		public string[] shaderKeywords;

		public MaterialGlobalIlluminationFlags giFlags;
	}

	[Tooltip("If true, clear baked lightmaps for this play session. Lightmaps will return when the scene is reloaded.")]
	public bool clearBakedLightmapsOnStart = true;

	[Tooltip("Emission brightness multiplier applied to item emission (0..1). Lower = darker emission.")]
	[Range(0f, 1f)]
	public float emissionIntensity = 0.5f;

	public GameObject flashlight;

	private LightmapData[] _previousLightmaps;

	private Color _prevAmbientGround;

	private Color _prevAmbientEquator;

	private Color _prevAmbientSky;

	private readonly List<RendererState> _modifiedRenderers = new List<RendererState>();

	private readonly Dictionary<Material, SavedMaterialData> _modifiedMaterials = new Dictionary<Material, SavedMaterialData>();

	private bool _restored;

	private static readonly HashSet<string> ProtectedBloodNames = new HashSet<string> { "bloodyfloorbetterblood", "batbloody", "bloodbed" };

	private IEnumerator Start()
	{
		yield return new WaitForSeconds(2f);
		if (clearBakedLightmapsOnStart & (PlayerPrefs.GetInt("Darker", clearBakedLightmapsOnStart ? 1 : 0) == 1))
		{
			SceneManager.sceneUnloaded += OnSceneUnloaded;
			ClearBakedLightmapsForSession();
			if (flashlight != null)
			{
				flashlight.SetActive(true);
				Flashlight component = flashlight.GetComponent<Flashlight>();
				if (component != null)
				{
					component.used = true;
				}
			}
			ApplyEmissionToItemsInHand();
		}
	}

	private void OnDisable()
	{
		RestoreLightingForSession();
		SceneManager.sceneUnloaded -= OnSceneUnloaded;
	}

	private void OnDestroy()
	{
		RestoreLightingForSession();
		SceneManager.sceneUnloaded -= OnSceneUnloaded;
	}

	private void OnApplicationQuit()
	{
		RestoreLightingForSession();
	}

	private void OnSceneUnloaded(Scene scene)
	{
		RestoreLightingForSession();
	}

	private void ClearBakedLightmapsForSession()
	{
		if (_restored)
		{
			_restored = false;
		}
		_previousLightmaps = LightmapSettings.lightmaps;
		_prevAmbientGround = RenderSettings.ambientGroundColor;
		_prevAmbientEquator = RenderSettings.ambientEquatorColor;
		_prevAmbientSky = RenderSettings.ambientSkyColor;
		LightmapSettings.lightmaps = new LightmapData[0];
		RenderSettings.ambientGroundColor = Color.black;
		RenderSettings.ambientEquatorColor = Color.black;
		RenderSettings.ambientSkyColor = Color.black;
		Renderer[] renderers = Resources.FindObjectsOfTypeAll<Renderer>();
		foreach (Renderer renderer in renderers)
		{
			if (renderer.gameObject.scene.isLoaded)
			{
				RendererState state = new RendererState();
				state.renderer = renderer;
				state.lightmapIndex = renderer.lightmapIndex;
				state.lightmapScaleOffset = renderer.lightmapScaleOffset;
				state.lightProbeUsage = renderer.lightProbeUsage;
				state.reflectionProbeUsage = renderer.reflectionProbeUsage;
				_modifiedRenderers.Add(state);
				renderer.lightmapIndex = -1;
				renderer.lightmapScaleOffset = Vector4.zero;
				renderer.lightProbeUsage = LightProbeUsage.Off;
				renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
			}
		}
		AdjustMaterialsForSession();
	}

	private void AdjustMaterialsForSession()
	{
		Renderer[] renderers = Resources.FindObjectsOfTypeAll<Renderer>();
		foreach (Renderer renderer in renderers)
		{
			if (!renderer.gameObject.scene.isLoaded)
			{
				continue;
			}
			Material[] materials = renderer.materials;
			foreach (Material material in materials)
			{
				if (material == null)
				{
					continue;
				}
				SaveMaterialIfNeeded(material);
				string colorProp = null;
				Color color = new Color(0f, 0f, 0f, 0f);
				if (material.HasProperty("_Color"))
				{
					colorProp = "_Color";
					color = material.GetColor(colorProp);
				}
				else if (material.HasProperty("_BaseColor"))
				{
					colorProp = "_BaseColor";
					color = material.GetColor(colorProp);
				}
				bool isItem = false;
				MonoBehaviour[] behaviours = renderer.gameObject.GetComponents<MonoBehaviour>();
				foreach (MonoBehaviour behaviour in behaviours)
				{
					if (!(behaviour == null))
					{
						string typeName = behaviour.GetType().Name.ToLowerInvariant();
						if (typeName.Contains("item") || typeName.Contains("pickup") || typeName.Contains("collectible"))
						{
							isItem = true;
							break;
						}
					}
				}
				if (!IsProtectedBlood(renderer.transform) && colorProp != null)
				{
					material.SetVector(colorProp, Color.white);
				}
				if (material.HasProperty("_Metallic"))
				{
					material.SetFloat("_Metallic", 0f);
				}
				if (material.HasProperty("_Glossiness"))
				{
					material.SetFloat("_Glossiness", 0f);
				}
				if (material.HasProperty("_Smoothness"))
				{
					material.SetFloat("_Smoothness", 0f);
				}
				material.DisableKeyword("_METALLICGLOSSMAP");
				material.DisableKeyword("_SPECULARHIGHLIGHTS_OFF");
				if (!isItem || IsNamedVase(renderer.transform))
				{
					continue;
				}
				SaveMaterialIfNeeded(material);
				if (material.HasProperty("_EmissionColor"))
				{
					if (material.mainTexture.name == "GrannyPainting")
					{
						material.SetVector("_EmissionColor", Color.white);
					}
					else if (!(color == new Color(0f, 0f, 0f, 0f)))
					{
						material.SetVector("_EmissionColor", color * emissionIntensity);
					}
				}
				ApplyEmissionMap(material);
			}
		}
	}

	private static void ApplyEmissionMap(Material material)
	{
		Texture mainTex = null;
		if (material.HasProperty("_MainTex"))
		{
			mainTex = material.GetTexture("_MainTex");
		}
		else if (material.HasProperty("_BaseMap"))
		{
			mainTex = material.GetTexture("_BaseMap");
		}
		if (mainTex != null && material.HasProperty("_EmissionMap"))
		{
			material.SetTexture("_EmissionMap", mainTex);
		}
		material.EnableKeyword("_EMISSION");
		material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
	}

	private static bool IsProtectedBlood(Transform t)
	{
		while (t != null)
		{
			if (ProtectedBloodNames.Contains(t.name.ToLowerInvariant()))
			{
				return true;
			}
			t = t.parent;
		}
		return false;
	}

	private static bool IsNamedVase(Transform t)
	{
		while (t != null)
		{
			if (t.name.Equals("Vase", System.StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			t = t.parent;
		}
		return false;
	}

	private void ApplyEmissionToItemsInHand()
	{
		PlayerInventory inventory = Object.FindObjectOfType<PlayerInventory>();
		if (inventory == null)
		{
			return;
		}
		GameObject[] hands = new GameObject[16]
		{
			inventory.vaseHand, inventory.padlockKeyHand, inventory.masterKeyHand, inventory.hammerHand, inventory.cuttingPliersHand, inventory.safeKeyHand, inventory.padlockCodeHand, inventory.batteryHand, inventory.screwdriverHand, inventory.chestKeyHand,
			inventory.p1Hand, inventory.p2Hand, inventory.p3Hand, inventory.p4Hand, inventory.p5Hand, inventory.boxCodeHand
		};
		foreach (GameObject hand in hands)
		{
			if (hand == null)
			{
				continue;
			}
			Renderer[] renderers = hand.GetComponentsInChildren<Renderer>(true);
			foreach (Renderer renderer in renderers)
			{
				if (IsNamedVase(renderer.transform))
				{
					continue;
				}
				Material[] materials = renderer.materials;
				foreach (Material material in materials)
				{
					if (material == null)
					{
						continue;
					}
					SaveMaterialIfNeeded(material);
					Color color = new Color(0f, 0f, 0f, 0f);
					if (material.HasProperty("_Color"))
					{
						color = material.GetColor("_Color");
					}
					else if (material.HasProperty("_BaseColor"))
					{
						color = material.GetColor("_BaseColor");
					}
					if (material.HasProperty("_EmissionColor") && !(color == new Color(0f, 0f, 0f, 0f)))
					{
						material.SetVector("_EmissionColor", color * emissionIntensity);
					}
					ApplyEmissionMap(material);
				}
			}
		}
	}

	private void SaveMaterialIfNeeded(Material m)
	{
		if (m == null || _modifiedMaterials.ContainsKey(m))
		{
			return;
		}
		SavedMaterialData data = new SavedMaterialData();
		if (m.HasProperty("_Color"))
		{
			data.colorPropName = "_Color";
			data.hadColor = true;
			data.color = m.GetColor("_Color");
		}
		else if (m.HasProperty("_BaseColor"))
		{
			data.colorPropName = "_BaseColor";
			data.hadColor = true;
			data.color = m.GetColor("_BaseColor");
		}
		if (m.HasProperty("_Metallic"))
		{
			data.hadMetallic = true;
			data.metallic = m.GetFloat("_Metallic");
		}
		if (m.HasProperty("_Glossiness"))
		{
			data.hadGlossiness = true;
			data.glossiness = m.GetFloat("_Glossiness");
		}
		if (m.HasProperty("_Smoothness"))
		{
			data.hadSmoothness = true;
			data.smoothness = m.GetFloat("_Smoothness");
		}
		if (m.HasProperty("_EmissionColor"))
		{
			data.hadEmissionColor = true;
			data.emissionColor = m.GetColor("_EmissionColor");
		}
		if (m.HasProperty("_EmissionMap"))
		{
			data.emissionMap = m.GetTexture("_EmissionMap");
		}
		data.shaderKeywords = m.shaderKeywords;
		data.giFlags = m.globalIlluminationFlags;
		_modifiedMaterials.Add(m, data);
	}

	public void RestoreLightingForSession()
	{
		if (_restored)
		{
			return;
		}
		_restored = true;
		foreach (RendererState state in _modifiedRenderers)
		{
			if (!(state.renderer == null))
			{
				state.renderer.lightmapIndex = state.lightmapIndex;
				state.renderer.lightmapScaleOffset = state.lightmapScaleOffset;
				state.renderer.lightProbeUsage = state.lightProbeUsage;
				state.renderer.reflectionProbeUsage = state.reflectionProbeUsage;
			}
		}
		_modifiedRenderers.Clear();
		foreach (KeyValuePair<Material, SavedMaterialData> pair in _modifiedMaterials)
		{
			Material m = pair.Key;
			SavedMaterialData data = pair.Value;
			if (m == null)
			{
				continue;
			}
			if (data.hadColor && !string.IsNullOrEmpty(data.colorPropName))
			{
				m.SetVector(data.colorPropName, data.color);
			}
			if (data.hadMetallic)
			{
				m.SetFloat("_Metallic", data.metallic);
			}
			if (data.hadGlossiness)
			{
				m.SetFloat("_Glossiness", data.glossiness);
			}
			if (data.hadSmoothness)
			{
				m.SetFloat("_Smoothness", data.smoothness);
			}
			if (data.hadEmissionColor)
			{
				m.SetVector("_EmissionColor", data.emissionColor);
			}
			if (m.HasProperty("_EmissionMap"))
			{
				m.SetTexture("_EmissionMap", data.emissionMap);
			}
			if (data.shaderKeywords != null)
			{
				m.shaderKeywords = data.shaderKeywords;
			}
			m.globalIlluminationFlags = data.giFlags;
		}
		_modifiedMaterials.Clear();
		if (_previousLightmaps != null)
		{
			LightmapSettings.lightmaps = _previousLightmaps;
			_previousLightmaps = null;
		}
		RenderSettings.ambientGroundColor = _prevAmbientGround;
		RenderSettings.ambientEquatorColor = _prevAmbientEquator;
		RenderSettings.ambientSkyColor = _prevAmbientSky;
	}

	private static bool IsGrayish(Color c)
	{
		float max = Mathf.Max(c.r, Mathf.Max(c.g, c.b));
		float min = Mathf.Min(c.r, Mathf.Min(c.g, c.b));
		return max - min <= 0.05f;
	}
}

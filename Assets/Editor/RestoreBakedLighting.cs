using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Batchmode: Unity.exe -batchmode -quit -projectPath <project> -executeMethod RestoreBakedLighting.Apply -logFile log.txt
// Reads Restoration/Lighting/<Scene>.json (next to Assets/) (renderer path -> lightmap index + scale/offset, dumped from the
// shipped build with tools/lighting/dump_lm.py) and installs a BakedLightmapData object in each scene
// that points at the exported lightmaps (Assets/1_Scenes/<Scene>/Lightmap-N_comp_*) and LightProbes.
public static class RestoreBakedLighting
{
	[Serializable]
	private class Entry
	{
		public string path;
		public int index;
		public float[] st;
	}

	[Serializable]
	private class SceneData
	{
		public string scene;
		public int lightmapsMode;
		public int lightmapCount;
		public bool directional;
		public Entry[] renderers;
	}

	public static void Apply()
	{
		string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Restoration", "Lighting"));
		int failures = 0;
		foreach (string json in Directory.GetFiles(dir, "*.json"))
		{
			failures += ApplyScene(JsonUtility.FromJson<SceneData>(File.ReadAllText(json)));
		}
		Debug.Log("LIGHTING RESULT: failures=" + failures);
		if (failures > 0)
		{
			EditorApplication.Exit(1);
		}
	}

	private static string PathOf(Transform t)
	{
		List<string> parts = new List<string>();
		while (t != null)
		{
			parts.Add(t.name + "#" + (t.parent != null ? t.GetSiblingIndex() : -1));
			t = t.parent;
		}
		parts.Reverse();
		return string.Join("/", parts);
	}

	private static int ApplyScene(SceneData data)
	{
		string scenePath = "Assets/1_Scenes/" + data.scene + ".unity";
		Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

		// Remove an earlier install so this can be re-run.
		foreach (BakedLightmapData old in UnityEngine.Object.FindObjectsByType<BakedLightmapData>(FindObjectsInactive.Include, FindObjectsSortMode.None))
		{
			UnityEngine.Object.DestroyImmediate(old.gameObject);
		}

		Dictionary<string, List<Renderer>> byPath = new Dictionary<string, List<Renderer>>();
		foreach (GameObject root in scene.GetRootGameObjects())
		{
			foreach (Renderer r in root.GetComponentsInChildren<Renderer>(true))
			{
				string p = PathOf(r.transform);
				if (!byPath.TryGetValue(p, out List<Renderer> list))
				{
					byPath[p] = list = new List<Renderer>();
				}
				list.Add(r);
			}
		}

		string dir = "Assets/1_Scenes/" + data.scene + "/";
		Texture2D[] color = new Texture2D[data.lightmapCount];
		Texture2D[] dirMaps = new Texture2D[data.directional ? data.lightmapCount : 0];
		int failures = 0;
		for (int i = 0; i < data.lightmapCount; i++)
		{
			color[i] = AssetDatabase.LoadAssetAtPath<Texture2D>(dir + "Lightmap-" + i + "_comp_light.texture2D");
			if (color[i] == null) { Debug.LogError("LIGHTING missing " + dir + "Lightmap-" + i + "_comp_light"); failures++; }
			if (data.directional)
			{
				dirMaps[i] = AssetDatabase.LoadAssetAtPath<Texture2D>(dir + "Lightmap-" + i + "_comp_dir.texture2D");
				if (dirMaps[i] == null) { Debug.LogError("LIGHTING missing " + dir + "Lightmap-" + i + "_comp_dir"); failures++; }
			}
		}
		LightProbes probes = AssetDatabase.LoadAssetAtPath<LightProbes>(dir + "LightProbes.asset");

		List<BakedLightmapData.RendererLightmap> entries = new List<BakedLightmapData.RendererLightmap>();
		foreach (Entry e in data.renderers)
		{
			if (!byPath.TryGetValue(e.path, out List<Renderer> found) || found.Count != 1)
			{
				Debug.LogError("LIGHTING " + data.scene + ": " + (found == null ? "no" : found.Count.ToString()) + " renderer(s) at " + e.path);
				failures++;
				continue;
			}
			entries.Add(new BakedLightmapData.RendererLightmap
			{
				renderer = found[0],
				lightmapIndex = e.index,
				lightmapScaleOffset = new Vector4(e.st[0], e.st[1], e.st[2], e.st[3])
			});
		}

		GameObject go = new GameObject("BakedLightmapData (restoration)");
		BakedLightmapData comp = go.AddComponent<BakedLightmapData>();
		comp.lightmapsMode = (LightmapsMode)data.lightmapsMode;
		comp.lightmapColor = color;
		comp.lightmapDir = dirMaps;
		comp.lightProbes = probes;
		comp.renderers = entries.ToArray();
		EditorSceneManager.MarkSceneDirty(scene);
		EditorSceneManager.SaveScene(scene);
		Debug.Log("LIGHTING " + data.scene + ": " + entries.Count + "/" + data.renderers.Length + " renderers, " + color.Count(c => c != null) + " lightmaps, dir=" + dirMaps.Count(c => c != null) + ", probes=" + (probes != null ? probes.count.ToString() : "none"));
		return failures;
	}
}

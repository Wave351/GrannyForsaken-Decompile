using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Restoration test harness, not part of the original game. It does nothing unless the
// player is started with -smoketest. Use: "Granny Forsaken.exe" -batchmode -nographics -smoketest -logFile log.txt
// It walks through the scenes and logs each exception, so a headless run shows whether
// the ported scripts throw. It then quits.
// Add -screenshots <folder> (and leave out -nographics so the player renders off-screen) to
// save PNGs of each stage, e.g. to check the shaders: -batchmode -smoketest -screenshots shots
public class SmokeTest : MonoBehaviour
{
	private int exceptions;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Boot()
	{
		if (Array.IndexOf(Environment.GetCommandLineArgs(), "-smoketest") < 0)
		{
			return;
		}
		GameObject go = new GameObject("SmokeTest");
		DontDestroyOnLoad(go);
		go.AddComponent<SmokeTest>();
	}

	private void Awake()
	{
		Application.logMessageReceived += (msg, stack, type) =>
		{
			if (type == LogType.Exception || type == LogType.Error)
			{
				exceptions++;
			}
		};
	}

	private string lastState;

	private IEnumerator Watchdog()
	{
		yield return new WaitForSecondsRealtime(deadline);
		Debug.LogError("SMOKE: watchdog quit after " + deadline + "s, errors " + exceptions);
		Application.Quit(2);
	}

	private string shotDir;

	// Saves a PNG of the current frame when -screenshots <folder> was passed.
	// A batchmode player has no backbuffer, so ScreenCapture cannot be used: every camera is
	// rendered into a RenderTexture instead (image effects such as the PSX pass still run), with
	// Screen Space Overlay canvases switched to the top camera for that one render.
	private IEnumerator Shot(string name)
	{
		if (shotDir == null)
		{
			yield break;
		}
		yield return new WaitForEndOfFrame();
		try
		{
			Texture2D tex = RenderFrame(1280, 720);
			string path = System.IO.Path.Combine(shotDir, name + ".png");
			System.IO.File.WriteAllBytes(path, tex.EncodeToPNG());
			Debug.Log("SMOKE SHOT " + path + " " + tex.width + "x" + tex.height + " avg=" + AverageColor(tex));
			Destroy(tex);
		}
		catch (Exception e)
		{
			Debug.LogWarning("SMOKE SHOT " + name + " failed: " + e.Message);
		}
	}

	private static Texture2D RenderFrame(int width, int height)
	{
		List<Camera> cams = new List<Camera>();
		foreach (Camera c in Camera.allCameras)
		{
			if (c.targetTexture == null)
			{
				cams.Add(c);
			}
		}
		cams.Sort((x, y) => x.depth.CompareTo(y.depth));
		Camera top = cams.Count > 0 ? cams[cams.Count - 1] : null;

		List<Canvas> overlays = new List<Canvas>();
		int topMask = top != null ? top.cullingMask : 0;
		if (top != null)
		{
			foreach (Canvas cv in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
			{
				if (cv.isRootCanvas && cv.isActiveAndEnabled && cv.renderMode == RenderMode.ScreenSpaceOverlay)
				{
					overlays.Add(cv);
					cv.renderMode = RenderMode.ScreenSpaceCamera;
					cv.worldCamera = top;
					cv.planeDistance = top.nearClipPlane + 0.01f;
					// Overlay canvases ignore the culling mask, camera-space ones do not
					// (the Warning camera's mask is Nothing).
					top.cullingMask |= 1 << cv.gameObject.layer;
				}
			}
			Canvas.ForceUpdateCanvases();
		}

		RenderTexture rt = RenderTexture.GetTemporary(width, height, 24, RenderTextureFormat.ARGB32);
		RenderTexture prevActive = RenderTexture.active;
		RenderTexture.active = rt;
		GL.Clear(true, true, Color.black);
		foreach (Camera c in cams)
		{
			c.targetTexture = rt;
			c.Render();
			c.targetTexture = null;
		}
		RenderTexture.active = rt;
		Texture2D tex = new Texture2D(width, height, TextureFormat.RGB24, false);
		tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
		tex.Apply();
		RenderTexture.active = prevActive;
		RenderTexture.ReleaseTemporary(rt);

		foreach (Canvas cv in overlays)
		{
			cv.renderMode = RenderMode.ScreenSpaceOverlay;
		}
		if (top != null)
		{
			top.cullingMask = topMask;
		}
		return tex;
	}

	// Logs the baked lighting state, then shoots the same frame with lightmaps removed; if the two
	// shots match, the lightmaps are not being rendered.
	private IEnumerator LightmapCheck(string name)
	{
		if (shotDir == null)
		{
			yield break;
		}
		int mapped = 0, total = 0;
		foreach (Renderer r in FindObjectsByType<Renderer>(FindObjectsSortMode.None))
		{
			total++;
			if (r.lightmapIndex >= 0 && r.lightmapIndex < 65534)
			{
				mapped++;
			}
		}
		Debug.Log("SMOKE LIGHT lightmaps=" + LightmapSettings.lightmaps.Length + " mode=" + LightmapSettings.lightmapsMode + " lightmappedRenderers=" + mapped + "/" + total + " ambientDC=" + RenderSettings.ambientProbe[0, 0].ToString("F4"));
		LightmapData[] saved = LightmapSettings.lightmaps;
		LightmapSettings.lightmaps = new LightmapData[0];
		yield return new WaitForSecondsRealtime(0.5f);
		yield return Shot(name);
		LightmapSettings.lightmaps = saved;
		yield return new WaitForSecondsRealtime(0.5f);

		// Same view without post-processing, to see how much the profile's colour grading
		// (post-exposure, tonemapping) contributes.
		List<Behaviour> layers = new List<Behaviour>();
		foreach (UnityEngine.Rendering.PostProcessing.PostProcessLayer layer in FindObjectsByType<UnityEngine.Rendering.PostProcessing.PostProcessLayer>(FindObjectsSortMode.None))
		{
			if (layer.enabled)
			{
				layer.enabled = false;
				layers.Add(layer);
			}
		}
		yield return new WaitForSecondsRealtime(0.5f);
		yield return Shot(name.Replace("no_lightmaps", "no_postprocessing"));
		foreach (Behaviour layer in layers)
		{
			layer.enabled = true;
		}
		yield return new WaitForSecondsRealtime(0.5f);
		yield return Shot(name.Replace("no_lightmaps", "again"));
	}

	// Logs what every TextMeshPro text is actually drawing, to diagnose blank UI.
	private static void LogUiState()
	{
		Debug.Log("SMOKE UI screen=" + Screen.width + "x" + Screen.height + " cameras=" + Camera.allCamerasCount);
		foreach (Canvas cv in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
		{
			Debug.Log("SMOKE UI canvas " + cv.name + " mode=" + cv.renderMode + " scale=" + cv.scaleFactor + " rect=" + ((RectTransform)cv.transform).rect + " active=" + cv.isActiveAndEnabled);
		}
		foreach (TMPro.TMP_Text t in FindObjectsByType<TMPro.TMP_Text>(FindObjectsSortMode.None))
		{
			t.ForceMeshUpdate();
			Material m = t.fontSharedMaterial;
			Texture atlas = m != null ? m.GetTexture("_MainTex") : null;
			Debug.Log("SMOKE UI text " + t.name + " active=" + t.isActiveAndEnabled + " chars=" + t.textInfo.characterCount + " verts=" + (t.mesh != null ? t.mesh.vertexCount : -1)
				+ " rect=" + t.rectTransform.rect + " color=" + t.color + " alpha=" + t.alpha
				+ " shader=" + (m != null ? m.shader.name + " supported=" + m.shader.isSupported + " passes=" + m.shader.passCount : "none")
				+ " atlas=" + (atlas != null ? atlas.name + " " + atlas.width + "x" + atlas.height + " " + ((atlas is Texture2D t2) ? t2.format.ToString() : atlas.GetType().Name) : "none")
				+ " faceColor=" + (m != null && m.HasProperty("_FaceColor") ? m.GetColor("_FaceColor").ToString() : "-"));
		}
	}

	private static Color AverageColor(Texture2D tex)
	{
		Color32[] px = tex.GetPixels32();
		long r = 0, g = 0, b = 0;
		for (int i = 0; i < px.Length; i += 7)
		{
			r += px[i].r; g += px[i].g; b += px[i].b;
		}
		float n = (px.Length + 6) / 7 * 255f;
		return new Color(r / n, g / n, b / n);
	}

	private void Update()
	{
		PlayerController pc = PlayerController.Instance;
		string state = "scene=" + SceneManager.GetActiveScene().name + " darker=" + PlayerPrefs.GetInt("Darker", 0) + " pc=" + (pc != null) + " flashlight=" + (pc != null && pc.flashlight != null) + " flActive=" + (pc != null && pc.flashlight != null && pc.flashlight.activeSelf);
		if (state != lastState)
		{
			Debug.Log("SMOKE STATE t=" + Time.realtimeSinceStartup.ToString("F2") + " " + state);
			lastState = state;
		}
	}

	private float deadline = 180f;

	private IEnumerator Start()
	{
		Debug.Log("SMOKE: started in " + SceneManager.GetActiveScene().name);
		StartCoroutine(Watchdog());
		string[] args = Environment.GetCommandLineArgs();
		int si = Array.IndexOf(args, "-screenshots");
		if (si >= 0 && si + 1 < args.Length)
		{
			shotDir = System.IO.Path.GetFullPath(args[si + 1]);
			System.IO.Directory.CreateDirectory(shotDir);
		}
		yield return new WaitForSecondsRealtime(2f);
		LogUiState();
		yield return Shot("1_warning_2s");
		yield return new WaitForSecondsRealtime(4f);
		yield return Shot("2_warning_6s");
		yield return new WaitForSecondsRealtime(2f);
		Debug.Log("SMOKE: now in " + SceneManager.GetActiveScene().name + ", errors so far " + exceptions);
		// Go through the Menu first like a player would: its OptionsController writes the
		// settings (Darker etc.) that the game scene reads.
		SceneManager.LoadScene("Menu");
		yield return new WaitForSecondsRealtime(6f);
		yield return Shot("3_menu");
		yield return LightmapCheck("3b_menu_no_lightmaps");
		Debug.Log("SMOKE: menu ran, darker=" + PlayerPrefs.GetInt("Darker", -1) + " errors " + exceptions);
		SceneManager.LoadScene("Scene");
		float waited = 0f;
		while (PlayerController.Instance == null && waited < 60f)
		{
			waited += Time.unscaledDeltaTime;
			yield return null;
		}
		Debug.Log("SMOKE: player spawned after " + waited.ToString("F1") + "s, errors " + exceptions);
		yield return new WaitForSecondsRealtime(5f);
		yield return Shot("4_game_5s");
		yield return LightmapCheck("4b_game_no_lightmaps");
		yield return new WaitForSecondsRealtime(15f);
		yield return Shot("5_game_20s");
		yield return new WaitForSecondsRealtime(20f);
		PlayerController player = PlayerController.Instance;
		Debug.Log("SMOKE: Scene ran 40s, player=" + (player != null) + " pos=" + (player ? player.transform.position.ToString() : "-") + " dead=" + (player && player.playerDead) + " day=" + (DaysController.Instance ? DaysController.Instance.currentDay : -1) + " grannies=" + FindObjectsByType<EnemyAI>(FindObjectsSortMode.None).Length + " errors " + exceptions);
		foreach (EnemyAI enemy in FindObjectsByType<EnemyAI>(FindObjectsSortMode.None))
		{
			Debug.Log("SMOKE: " + enemy.name + " pos=" + enemy.transform.position + " target=" + (enemy.target ? enemy.target.name : "null") + " onNav=" + (enemy.agent && enemy.agent.isOnNavMesh));
		}
		Debug.Log("SMOKE: done, errors " + exceptions);
		Application.Quit();
	}
}

using UnityEngine;

public static class NoisePoint
{
	public static void CreateNoisePoint(Vector3 position, bool noAgression = false, bool halfAgression = false)
	{
		ClearNoisePoints();
		GameObject noise = new GameObject("NoisePoint");
		noise.tag = "NoisePoint";
		noise.transform.position = position;
		if (PlayerPrefs.GetInt("Vanilla", 0) == 1)
		{
			return;
		}
		GrannyAI granny = GameObject.Find("GrannyParent").GetComponent<GrannyAI>();
		if (granny.seeTimer > 0f || noAgression)
		{
			return;
		}
		if (halfAgression)
		{
			granny.noiseAgression += 0.5f;
		}
		else if (PlayerPrefs.GetInt("Paranoia", 0) == 1 && granny.noiseAgression < granny.noiseAggressionCap - 1f)
		{
			granny.noiseAgression = granny.noiseAggressionCap - 1f;
		}
		else
		{
			granny.noiseAgression += 1f;
		}
		PlayerPrefs.GetInt("Paranoia", 0);
		granny.noiseTimer = 10f;
		if ((bool)GameObject.Find("Player"))
		{
			GameObject.Find("Player").GetComponent<PlayerController>().stress += 20f;
		}
	}

	public static void ClearNoisePoints()
	{
		GameObject[] points = GameObject.FindGameObjectsWithTag("NoisePoint");
		for (int i = 0; i < points.Length; i++)
		{
			Object.Destroy(points[i]);
		}
	}
}

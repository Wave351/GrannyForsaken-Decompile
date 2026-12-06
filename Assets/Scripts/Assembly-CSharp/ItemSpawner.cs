using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
	public bool usePresets;

	public bool useSeeds;

	public int currentPreset;

	public GameObject[] presets;

	public PreSpawnItem[] items;

	public bool lostMode;

	public void Awake()
	{
		items = transform.GetComponentsInChildren<PreSpawnItem>();
		currentPreset = PlayerPrefs.GetInt("Preset", 0) + 1;
		if (currentPreset > 6)
		{
			currentPreset = 1;
		}
		if (lostMode && currentPreset > 5)
		{
			currentPreset = 1;
		}
		PlayerPrefs.SetInt("Preset", currentPreset);
	}

	public void Start()
	{
		SpawnItems();
	}

	public void SpawnItems()
	{
		if (usePresets)
		{
			presets[currentPreset - 1].SetActive(true);
		}
		if (useSeeds)
		{
			for (int i = 0; i < items.Length; i++)
			{
				items[i].Spawn();
			}
		}
	}
}

using UnityEngine;

public class GameOptionsController : MonoBehaviour
{
	public GameObject normalCreaks;

	public GameObject extremeCreaks;

	public GameObject forsakenCreaks;

	public GameObject nightmareObjects;

	public GameObject[] nightmareDisableShit;

	public void Start()
	{
		nightmareObjects.SetActive(false);
		if (PlayerPrefs.GetInt("Darker", 0) == 1)
		{
			RenderSettings.fog = true;
		}
		if (PlayerPrefs.GetInt("BlockAreas", 0) == 1)
		{
			nightmareObjects.SetActive(true);
			for (int i = 0; i < nightmareDisableShit.Length; i++)
			{
				nightmareDisableShit[i].SetActive(false);
			}
		}
		if (PlayerPrefs.GetInt("Creaks", 0) == 0)
		{
			normalCreaks.SetActive(false);
			extremeCreaks.SetActive(false);
			forsakenCreaks.SetActive(false);
		}
		else if (PlayerPrefs.GetInt("Creaks", 0) == 1)
		{
			Debug.Log("Creaks are enabled");
			if (PlayerPrefs.GetInt("Diff", 0) < 3)
			{
				Debug.Log("Normal creaks are enabled");
				normalCreaks.SetActive(true);
			}
			if (PlayerPrefs.GetInt("Diff", 0) == 3)
			{
				Debug.Log("Extreme creaks are enabled");
				normalCreaks.SetActive(false);
				extremeCreaks.SetActive(true);
				forsakenCreaks.SetActive(false);
			}
			if (PlayerPrefs.GetInt("Diff", 0) == 4)
			{
				Debug.Log("Forsaken creaks are enabled");
				normalCreaks.SetActive(false);
				extremeCreaks.SetActive(false);
				forsakenCreaks.SetActive(true);
			}
		}
	}
}

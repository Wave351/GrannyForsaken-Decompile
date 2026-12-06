using UnityEngine;

public class MakeCogColor : MonoBehaviour
{
	private void Start()
	{
		if (PlayerPrefs.GetInt("Darker", 0) == 0)
		{
			GetComponent<MeshRenderer>().material.color = new Color(0.24705882f, 0.1882353f, 0.09019608f, 1f);
		}
	}
}

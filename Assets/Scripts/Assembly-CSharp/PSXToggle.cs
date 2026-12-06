using PSXShaderKit;
using UnityEngine;

public class PSXToggle : MonoBehaviour
{
	private void Awake()
	{
		if (PlayerPrefs.GetInt("PSXMode", 0) == 0)
		{
			GetComponent<PSXShaderManager>().enabled = false;
			GetComponent<PSXPostProcessEffect>().enabled = false;
		}
	}
}

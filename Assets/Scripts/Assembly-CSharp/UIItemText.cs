using TMPro;
using UnityEngine;

public class UIItemText : MonoBehaviour
{
	public TextMeshProUGUI messageText;

	public float timer;

	public static UIItemText Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
	}

	private void Update()
	{
		if (timer > 0f)
		{
			timer -= Time.deltaTime;
		}
		else
		{
			messageText.enabled = false;
		}
	}

	public void ShowMessage(string message, float timeInSeconds = 5f)
	{
		messageText.text = message;
		timer = timeInSeconds;
		messageText.enabled = true;
	}
}

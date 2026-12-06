using UnityEngine;

public class ShowUIMessage : MonoBehaviour
{
	public string message;

	public UIMessageType messageType;

	public bool showOnLook;

	public void ShowMessage()
	{
		if (messageType == UIMessageType.Item)
		{
			UIItemText ui = UIItemText.Instance;
			ui.messageText.text = message;
			ui.timer = 0.01f;
			ui.messageText.enabled = true;
		}
		else if (messageType == UIMessageType.Info)
		{
			UIInfoText ui = UIInfoText.Instance;
			ui.messageText.text = message;
			ui.timer = 5f;
			ui.messageText.enabled = true;
		}
	}
}

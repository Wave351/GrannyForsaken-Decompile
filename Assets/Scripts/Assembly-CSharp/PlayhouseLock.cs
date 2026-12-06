using UnityEngine;

public class PlayhouseLock : Interactable
{
	public AudioClip unlock;

	public override void OnInteract()
	{
		base.OnInteract();
		if (PlayerInventory.Instance.holdingItem == ItemType.PlayhouseKey)
		{
			canInteract = false;
			GetComponent<Rigidbody>().isKinematic = false;
			transform.parent.Find("LekhusDoorParent").transform.Find("LekhusDoor").GetComponent<Door>().playhouseCantInteract = true;
			transform.parent.Find("LekhusDoorParent").transform.Find("LekhusDoor").GetComponent<Door>().isLocked = false;
		}
		else
		{
			UIInfoText ui = UIInfoText.Instance;
			ui.messageText.text = "I need the playhouse key";
			ui.timer = 5f;
			ui.messageText.enabled = true;
		}
	}
}

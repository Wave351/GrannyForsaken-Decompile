using UnityEngine;

public class PutMelon : Interactable
{
	public GameObject melon;

	public AudioClip put;

	public override void OnInteract()
	{
		base.OnInteract();
		if (PlayerInventory.Instance.holdingItem == ItemType.Melon)
		{
			melon.SetActive(true);
			canInteract = false;
			SoundEffects.Instance.audioSource.PlayOneShot(put);
			PlayerInventory.Instance.holdingItem = ItemType.None;
			PlayerInventory.Instance.melonHand.SetActive(false);
		}
		else
		{
			UIInfoText ui = UIInfoText.Instance;
			ui.messageText.text = "Maybe I can cut something with this";
			ui.timer = 5f;
			ui.messageText.enabled = true;
		}
	}
}

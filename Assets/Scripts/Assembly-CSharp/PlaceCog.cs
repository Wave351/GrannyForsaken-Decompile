using UnityEngine;

public class PlaceCog : Interactable
{
	public AudioClip place;

	public override void OnInteract()
	{
		base.OnInteract();
		if (PlayerInventory.Instance.holdingItem == ItemType.Cog)
		{
			canInteract = false;
			PlayerInventory.Instance.holdingItem = ItemType.None;
			PlayerInventory.Instance.cogHand.SetActive(false);
			SoundEffects.Instance.audioSource.PlayOneShot(place);
			transform.parent.GetComponent<Animation>().Play("openToyLock");
			transform.parent.Find("Kugg2").gameObject.SetActive(true);
		}
		else
		{
			UIInfoText ui = UIInfoText.Instance;
			ui.messageText.text = "There's a cogwheel missing";
			ui.timer = 5f;
			ui.messageText.enabled = true;
		}
	}
}

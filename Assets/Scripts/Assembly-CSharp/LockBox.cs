using UnityEngine;

public class LockBox : Interactable
{
	public AudioClip putsCode;

	public override void OnInteract()
	{
		if (PlayerInventory.Instance.holdingItem == ItemType.BoxCode)
		{
			SoundEffects.Instance.PlaySound(putsCode);
			canInteract = false;
			GetComponent<Animation>().Play();
			GetComponent<AudioSource>().Play();
		}
		else
		{
			GetComponent<ShowUIMessage>().ShowMessage();
		}
	}
}

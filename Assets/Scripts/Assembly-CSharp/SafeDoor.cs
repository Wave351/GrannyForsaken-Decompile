using UnityEngine;

public class SafeDoor : Interactable
{
	public AudioClip lockedSound;

	public AudioClip unlockSound;

	public AudioClip safeOpenSound;

	public AnimationClip safeOpen;

	public override void OnInteract()
	{
		base.OnInteract();
		PlayerInventory inventory = PlayerInventory.Instance;
		if (inventory.holdingItem == ItemType.SafeKey)
		{
			inventory.holdingItem = ItemType.None;
			PlayerInventory.Instance.safeKeyHand.SetActive(false);
			SoundEffects.Instance.audioSource.PlayOneShot(unlockSound);
			GetComponent<Animation>().Play(safeOpen.name);
			canInteract = false;
			if (PlayerPrefs.GetInt("HearMore", 0) == 1)
			{
				NoisePoint.CreateNoisePoint(transform.position, true);
			}
		}
		else
		{
			SoundEffects.Instance.audioSource.PlayOneShot(lockedSound);
			GetComponent<ShowUIMessage>().ShowMessage();
		}
	}

	public void OnKeyTurnCompelete()
	{
		SoundEffects.Instance.audioSource.PlayOneShot(safeOpenSound);
	}
}

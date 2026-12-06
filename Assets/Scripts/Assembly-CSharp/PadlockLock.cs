using UnityEngine;

public class PadlockLock : Interactable
{
	public AudioClip unlockSound;

	public Rigidbody padlockHolder;

	public override void OnInteract()
	{
		base.OnInteract();
		if (PlayerInventory.Instance.holdingItem == ItemType.PadlockKey)
		{
			SoundEffects.Instance.audioSource.PlayOneShot(unlockSound);
			ExitDoor.Instance.padlockLockRemoved = true;
			padlockHolder.isKinematic = false;
			GetComponent<Rigidbody>().isKinematic = false;
			canInteract = false;
			LockProgression.Instance.BreakLock();
		}
		else
		{
			GetComponent<ShowUIMessage>().ShowMessage();
		}
	}
}

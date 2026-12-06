using UnityEngine;

public class PadlockCodeLock : Interactable
{
	public AudioClip usePadlock;

	public Animation holderUnlock;

	public override void OnInteract()
	{
		base.OnInteract();
		if (PlayerInventory.Instance.holdingItem == ItemType.PadlockCode)
		{
			SoundEffects.Instance.audioSource.PlayOneShot(usePadlock);
			GetComponent<Rigidbody>().isKinematic = false;
			holderUnlock.Play();
			canInteract = false;
			ExitDoor.Instance.padlockCodeRemoved = true;
			LockProgression.Instance.BreakLock();
		}
		else
		{
			GetComponent<ShowUIMessage>().ShowMessage();
		}
	}
}

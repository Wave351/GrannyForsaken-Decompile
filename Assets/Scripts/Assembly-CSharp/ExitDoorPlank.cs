using UnityEngine;

public class ExitDoorPlank : Interactable
{
	public AudioClip breakPlank;

	public override void OnInteract()
	{
		if (PlayerInventory.Instance.holdingItem == ItemType.Hammer)
		{
			SoundEffects.Instance.PlaySound(breakPlank);
			if (!ExitDoor.Instance.plankRemove1)
			{
				GetComponent<Rigidbody>().isKinematic = false;
				ExitDoor.Instance.plankRemove1 = true;
			}
			else
			{
				Object.Destroy(GetComponent<HingeJoint>());
				canInteract = false;
				ExitDoor.Instance.plankRemove2 = true;
				LockProgression.Instance.BreakLock();
			}
		}
		else
		{
			GetComponent<ShowUIMessage>().ShowMessage();
		}
	}
}

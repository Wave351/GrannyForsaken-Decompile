using UnityEngine;

public class AtticPlank : Interactable
{
	public AudioClip breakPlank;

	private void Start()
	{
		gameObject.layer = 0;
	}

	public override void OnInteract()
	{
		if (PlayerInventory.Instance.holdingItem == ItemType.Hammer)
		{
			SoundEffects.Instance.PlaySound(breakPlank);
			GetComponent<Rigidbody>().isKinematic = false;
			GetComponent<Rigidbody>().AddForce(transform.forward * 2f * -1f, ForceMode.Impulse);
			gameObject.layer = 7;
			canInteract = false;
		}
		else
		{
			GetComponent<ShowUIMessage>().ShowMessage();
		}
	}
}

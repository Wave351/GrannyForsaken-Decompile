using UnityEngine;

public class SpiderLock : Interactable
{
	public Animation doorslideSHIT;

	public Animation keySlideSHIT;

	public override void OnInteract()
	{
		base.OnInteract();
		if (PlayerInventory.Instance.holdingItem == ItemType.SpecialKey)
		{
			canInteract = false;
			PlayerInventory.Instance.holdingItem = ItemType.None;
			PlayerInventory.Instance.specialKeyHand.SetActive(false);
			doorslideSHIT.Play();
			keySlideSHIT.Play();
		}
		else
		{
			GetComponent<ShowUIMessage>().ShowMessage();
		}
	}
}

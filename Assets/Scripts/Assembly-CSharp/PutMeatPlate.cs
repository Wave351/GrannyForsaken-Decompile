using UnityEngine;

public class PutMeatPlate : Interactable
{
	public GameObject meat;

	public SpiderAi spider;

	public override void OnInteract()
	{
		base.OnInteract();
		if (PlayerInventory.Instance.holdingItem == ItemType.Meat)
		{
			canInteract = false;
			meat.SetActive(true);
			spider.eatMeat = true;
			PlayerInventory.Instance.holdingItem = ItemType.None;
			PlayerInventory.Instance.meatHand.SetActive(false);
		}
		else
		{
			GetComponent<ShowUIMessage>().ShowMessage();
		}
	}
}

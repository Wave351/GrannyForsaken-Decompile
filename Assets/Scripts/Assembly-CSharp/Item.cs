using UnityEngine;

public class Item : Interactable
{
	public ItemType itemType;

	public ItemSound itemSound;

	private void Start()
	{
		if (itemType == ItemType.PadlockCode)
		{
			if (ExitDoor.Instance.padlockLockOnly)
			{
				return;
			}
		}
		else if (itemType != ItemType.Battery)
		{
			return;
		}
		if (!ExitDoor.Instance.batteryAndPadlockOnly && !ExitDoor.Instance.extraLocks)
		{
			Object.Destroy(gameObject);
		}
	}

	public override void OnInteract()
	{
		PlayerInventory inventory = PlayerInventory.Instance;
		inventory.DropItems();
		inventory.holdingItem = itemType;
		inventory.GetItemInHand(itemType, itemSound);
		Object.Destroy(gameObject);
	}
}

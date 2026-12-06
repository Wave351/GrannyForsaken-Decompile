using UnityEngine;

public class PlacePainting : Interactable
{
	public GameObject p1;

	public GameObject p2;

	public GameObject p3;

	public GameObject p4;

	public GameObject p5;

	public bool p1Placed;

	public bool p2Placed;

	public bool p3Placed;

	public bool p4Placed;

	public bool p5Placed;

	public GrannyAI granny;

	public override void OnInteract()
	{
		base.OnInteract();
		PlayerInventory inventory = PlayerInventory.Instance;
		if (inventory.holdingItem == ItemType.PaintingPicture1)
		{
			inventory.holdingItem = ItemType.None;
			PlayerInventory.Instance.p1Hand.SetActive(false);
			p1.SetActive(true);
			p1Placed = true;
		}
		else if (inventory.holdingItem == ItemType.PaintingPicture2)
		{
			inventory.holdingItem = ItemType.None;
			PlayerInventory.Instance.p2Hand.SetActive(false);
			p2.SetActive(true);
			p2Placed = true;
		}
		else if (inventory.holdingItem == ItemType.PaintingPicture3)
		{
			inventory.holdingItem = ItemType.None;
			PlayerInventory.Instance.p3Hand.SetActive(false);
			p3.SetActive(true);
			p3Placed = true;
		}
		else if (inventory.holdingItem == ItemType.PaintingPicture4)
		{
			inventory.holdingItem = ItemType.None;
			PlayerInventory.Instance.p4Hand.SetActive(false);
			p4.SetActive(true);
			p4Placed = true;
		}
		else if (inventory.holdingItem == ItemType.PaintingPicture5)
		{
			inventory.holdingItem = ItemType.None;
			PlayerInventory.Instance.p5Hand.SetActive(false);
			p5.SetActive(true);
			p5Placed = true;
		}
		else
		{
			UIItemText.Instance.ShowMessage("There are pictures missing");
		}
		if (p1Placed && p2Placed && p3Placed && p4Placed && p5Placed)
		{
			canInteract = false;
			granny.paintingDone = true;
			UIItemText.Instance.ShowMessage("I should get Granny to see the painting");
		}
	}
}

using System.Collections;
using UnityEngine;

public class PlaceBook : Interactable
{
	public GameObject book;

	public Animation bookShelf;

	public override void OnInteract()
	{
		base.OnInteract();
		if (PlayerInventory.Instance.holdingItem == ItemType.Book)
		{
			canInteract = false;
			book.SetActive(true);
			PlayerInventory.Instance.holdingItem = ItemType.None;
			PlayerInventory.Instance.bookHand.SetActive(false);
			StartCoroutine(Booshelf());
		}
		else
		{
			GetComponent<ShowUIMessage>().ShowMessage();
		}
	}

	public IEnumerator Booshelf()
	{
		yield return new WaitForSeconds(3f);
		bookShelf.Play();
		bookShelf.GetComponent<AudioSource>().Play();
	}
}

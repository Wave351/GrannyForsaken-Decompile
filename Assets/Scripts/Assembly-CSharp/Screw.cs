using System.Collections;
using UnityEngine;

public class Screw : Interactable
{
	public Screwplate screwplate;

	public AudioClip unscrewSound;

	public override void OnInteract()
	{
		base.OnInteract();
		if (PlayerInventory.Instance.holdingItem == ItemType.Screwdriver)
		{
			transform.parent.GetComponent<Animation>().Play();
			SoundEffects.Instance.audioSource.PlayOneShot(unscrewSound);
			StartCoroutine(DestroyScrew(0.5f));
		}
		else
		{
			GetComponent<ShowUIMessage>().ShowMessage();
		}
	}

	public IEnumerator DestroyScrew(float delay)
	{
		yield return new WaitForSeconds(delay);
		screwplate.Unscrew();
		Object.Destroy(gameObject);
	}
}

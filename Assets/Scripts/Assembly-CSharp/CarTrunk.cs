using System.Collections;
using UnityEngine;

public class CarTrunk : Interactable
{
	public AudioSource audioSource;

	public AudioClip locked;

	public AudioClip open;

	public AudioClip close;

	public Animation anim;

	public AnimationClip openAnim;

	public AnimationClip closeAnim;

	public bool isOpen;

	public override void OnInteract()
	{
		if (PlayerInventory.Instance.holdingItem == ItemType.CarKey)
		{
			canInteract = false;
			if (!isOpen)
			{
				audioSource.PlayOneShot(open);
				anim.clip = openAnim;
			}
			else
			{
				audioSource.PlayOneShot(close);
				anim.clip = closeAnim;
			}
			anim.Play();
			StartCoroutine(InteractTrunk());
		}
		else
		{
			audioSource.PlayOneShot(locked);
			GetComponent<ShowUIMessage>().ShowMessage();
		}
	}

	public IEnumerator InteractTrunk()
	{
		yield return new WaitForSeconds(openAnim.length);
		// Original game sets this to false (not true), so the trunk stays open for good; isOpen is never toggled.
		canInteract = false;
	}
}

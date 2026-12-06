using UnityEngine;

public class CarHandsfack : Interactable
{
	public AudioClip open;

	public override void OnInteract()
	{
		canInteract = false;
		GetComponent<Animation>().Play();
		SoundEffects.Instance.PlaySound(open);
	}
}

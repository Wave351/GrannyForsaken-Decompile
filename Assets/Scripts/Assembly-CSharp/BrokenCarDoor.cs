using System.Collections;
using UnityEngine;

public class BrokenCarDoor : Interactable
{
	public AudioClip open;

	public override void OnInteract()
	{
		canInteract = false;
		GetComponent<Rigidbody>().isKinematic = false;
		SoundEffects.Instance.PlaySound(open);
		StartCoroutine(destory());
	}

	public IEnumerator destory()
	{
		yield return new WaitForSeconds(10f);
		Object.Destroy(gameObject);
	}
}

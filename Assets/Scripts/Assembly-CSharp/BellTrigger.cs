using System.Collections;
using UnityEngine;

public class BellTrigger : MonoBehaviour
{
	public Animation bell;

	public AudioClip bellRing;

	public bool canRing = true;

	public void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && canRing && !PlayerController.Instance.isCrouching)
		{
			bell.Play();
			bell.GetComponent<AudioSource>().PlayOneShot(bellRing);
			canRing = false;
			NoisePoint.CreateNoisePoint(transform.position, true);
			StartCoroutine(ResetBell());
		}
	}

	public IEnumerator ResetBell()
	{
		yield return new WaitForSeconds(1f);
		canRing = true;
	}
}

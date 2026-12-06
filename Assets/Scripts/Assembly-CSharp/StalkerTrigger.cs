using System.Collections;
using UnityEngine;

public class StalkerTrigger : MonoBehaviour
{
	public Animation stalker;

	public AudioClip stalkerSound;

	public void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			stalker.gameObject.SetActive(true);
			stalker.Play();
			SoundEffects.Instance.audioSource.PlayOneShot(stalkerSound);
			StartCoroutine(stalkerHides());
		}
	}

	public IEnumerator stalkerHides()
	{
		yield return new WaitForSeconds(stalker.GetClip("stalkerHides").length);
		stalker.gameObject.SetActive(false);
	}
}

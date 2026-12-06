using System.Collections;
using UnityEngine;

public class PullGuiltione : Interactable
{
	public GameObject melon;

	public GameObject melonCut;

	public Transform noiseGenerator;

	public AudioClip pullSound;

	public override void OnInteract()
	{
		base.OnInteract();
		canInteract = false;
		SoundEffects.Instance.audioSource.PlayOneShot(pullSound);
		transform.parent.GetComponent<Animation>().Play();
		NoisePoint.CreateNoisePoint(noiseGenerator.position, true);
		StartCoroutine(PullGuilitone());
	}

	public IEnumerator PullGuilitone()
	{
		yield return new WaitForSeconds(0.8f);
		if (melon.activeSelf)
		{
			melon.SetActive(false);
			melonCut.SetActive(true);
		}
		yield return new WaitForSeconds(2.5f);
		canInteract = true;
	}
}

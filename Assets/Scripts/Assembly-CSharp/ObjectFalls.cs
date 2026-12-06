using System;
using UnityEngine;

public class ObjectFalls : MonoBehaviour
{
	public AudioClip fallSound;

	public Action OnFall;

	public bool dontFall;

	public void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("MakesNoise") && !dontFall)
		{
			GetComponent<AudioSource>().PlayOneShot(fallSound);
			GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(0.9f, 1.1f);
			dontFall = true;
			OnFall?.Invoke();
			NoisePoint.CreateNoisePoint(transform.parent.position);
		}
	}
}

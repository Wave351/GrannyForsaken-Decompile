using System.Collections;
using UnityEngine;

public class CreakingFloor : MonoBehaviour
{
	public AudioClip floorCreakSound;

	public bool canCreak = true;

	public void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && !other.GetComponent<PlayerController>().isCrouching && canCreak)
		{
			GetComponent<AudioSource>().PlayOneShot(floorCreakSound);
			GetComponent<AudioSource>().pitch = Random.Range(0.9f, 1.1f);
			NoisePoint.CreateNoisePoint(transform.position, true);
			canCreak = false;
			StartCoroutine(ResetCreakingFloor());
		}
	}

	public IEnumerator ResetCreakingFloor()
	{
		yield return new WaitForSeconds(0.5f);
		canCreak = true;
	}
}

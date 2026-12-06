using UnityEngine;

public class RagdollFalls : MonoBehaviour
{
	public AudioClip fallFloor;

	public AudioClip fallGrass;

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("MakesNoise"))
		{
			GetComponent<AudioSource>().PlayOneShot(fallFloor);
		}
		else
		{
			GetComponent<AudioSource>().PlayOneShot(fallGrass);
		}
	}
}

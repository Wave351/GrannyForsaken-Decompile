using UnityEngine;

public class EnemyFootsteps : MonoBehaviour
{
	public AudioClip[] steps;

	public AudioClip[] grassSteps;

	public Transform groundChecker;

	public LayerMask layers;

	private AudioSource audioSource;

	public void Awake()
	{
		audioSource = GetComponent<AudioSource>();
	}

	public void Step()
	{
		RaycastHit hit;
		if (Physics.Raycast(groundChecker.position, Vector3.down, out hit, 2f, layers))
		{
			if (hit.collider.gameObject.tag == "grass")
			{
				audioSource.PlayOneShot(grassSteps[Random.Range(0, grassSteps.Length)]);
			}
			else
			{
				audioSource.PlayOneShot(steps[Random.Range(0, steps.Length)]);
			}
		}
	}
}

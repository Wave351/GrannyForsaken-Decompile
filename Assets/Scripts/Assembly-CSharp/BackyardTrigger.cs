using UnityEngine;

public class BackyardTrigger : MonoBehaviour
{
	public bool isInBackyard;

	public bool fadeIn;

	public AudioSource backyardMusic;

	public BackyardTrigger backyardTrigger;

	private void Update()
	{
		if (!isInBackyard)
		{
			return;
		}
		if (fadeIn)
		{
			if (backyardMusic.volume < 0.5f)
			{
				backyardMusic.volume += Time.deltaTime * 0.5f;
			}
		}
		else
		{
			backyardMusic.volume -= Time.deltaTime * 0.5f;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			if (isInBackyard)
			{
				fadeIn = true;
			}
			else
			{
				backyardTrigger.fadeIn = false;
			}
		}
	}
}

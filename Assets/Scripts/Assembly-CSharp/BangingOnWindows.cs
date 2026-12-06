using UnityEngine;

public class BangingOnWindows : MonoBehaviour
{
	public AudioSource[] bangingWindows;

	public AudioSource[] screaming;

	public AudioSource[] knockingDoors;

	private void Start()
	{
		InvokeRepeating("PlayRandomBangingSound", Random.Range(30, 300), Random.Range(30, 300));
		InvokeRepeating("PlayRandomScreamingSound", Random.Range(30, 300), Random.Range(30, 300));
		InvokeRepeating("PlayRandomKnockingSound", Random.Range(30, 300), Random.Range(30, 300));
	}

	public void PlayRandomBangingSound()
	{
		PlayRandom(bangingWindows);
	}

	public void PlayRandomScreamingSound()
	{
		PlayRandom(screaming);
	}

	public void PlayRandomKnockingSound()
	{
		PlayRandom(knockingDoors);
	}

	private static void PlayRandom(AudioSource[] sources)
	{
		if (Random.Range(0, 10) == 1 && sources.Length != 0)
		{
			sources[Random.Range(0, sources.Length)].Play();
		}
	}
}

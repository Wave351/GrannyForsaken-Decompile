using UnityEngine;

public class EnemyVoiceLines : MonoBehaviour
{
	public AudioClip[] voiceLines;

	public void Talk()
	{
		int index = Random.Range(0, voiceLines.Length);
		GetComponent<AudioSource>().Stop();
		GetComponent<AudioSource>().PlayOneShot(voiceLines[index]);
	}
}

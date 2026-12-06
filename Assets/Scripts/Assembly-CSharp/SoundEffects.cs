using UnityEngine;

public class SoundEffects : MonoBehaviour
{
	public AudioSource audioSource;

	public static SoundEffects Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
	}

	public void PlaySound(AudioClip clip)
	{
		audioSource.PlayOneShot(clip);
	}

	public void PlaySound3D(AudioClip clip, Vector3 position)
	{
		AudioSource.PlayClipAtPoint(clip, position);
	}
}

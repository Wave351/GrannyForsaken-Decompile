using UnityEngine;

public class PrisonLocks : MonoBehaviour
{
	public Animation prisonDoor;

	public AudioClip closeClip;

	public AudioClip openClip;

	public AudioClip lockedClip;

	public AnimationClip closeAnim;

	public AnimationClip openAnim;

	public AnimationClip lockedAnim;

	public bool isClosed;

	public CameraPrison cameraPrison;

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player" && !isClosed)
		{
			isClosed = true;
			prisonDoor.Play(closeAnim.name);
			prisonDoor.GetComponent<AudioSource>().PlayOneShot(closeClip);
			NoisePoint.CreateNoisePoint(transform.position, true);
			cameraPrison.beep = true;
		}
	}
}

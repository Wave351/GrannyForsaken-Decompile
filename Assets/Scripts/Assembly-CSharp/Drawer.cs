using System.Collections;
using UnityEngine;

public class Drawer : Interactable
{
	public bool isClosed = true;

	public AnimationClip closeClip;

	public AnimationClip openClip;

	public AudioClip openSound;

	public AudioClip closeSound;

	private Animation drawerAnim;

	private AudioSource audioSource;

	public void Awake()
	{
		drawerAnim = GetComponent<Animation>();
		audioSource = GetComponent<AudioSource>();
	}

	public override void OnInteract()
	{
		canInteract = false;
		AnimationClip clip;
		if (!isClosed)
		{
			isClosed = true;
			drawerAnim.Play(closeClip.name);
			audioSource.PlayOneShot(closeSound);
			clip = closeClip;
		}
		else
		{
			isClosed = false;
			drawerAnim.Play(openClip.name);
			audioSource.PlayOneShot(openSound);
			clip = openClip;
		}
		StartCoroutine(InteractableAgain(clip.length));
	}

	public IEnumerator InteractableAgain(float timeInSeconds)
	{
		yield return new WaitForSeconds(timeInSeconds);
		canInteract = true;
	}

	public void Close()
	{
		canInteract = false;
		isClosed = true;
		drawerAnim.Play(closeClip.name);
		audioSource.PlayOneShot(closeSound);
		StartCoroutine(InteractableAgain(closeClip.length));
	}

	public void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			Physics.IgnoreCollision(other, GetComponent<MeshCollider>(), true);
		}
	}

	public void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			Physics.IgnoreCollision(other, GetComponent<MeshCollider>(), false);
		}
	}
}

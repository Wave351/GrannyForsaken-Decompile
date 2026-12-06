using System.Collections;
using UnityEngine;

public class Cabinet : Interactable
{
	public bool isClosed = true;

	public AnimationClip closeClip;

	public AnimationClip openClip;

	public AudioClip openSound;

	public AudioClip closeSound;

	private Animation cabinetAnim;

	private AudioSource audioSource;

	public void Awake()
	{
		cabinetAnim = GetComponent<Animation>();
		audioSource = GetComponent<AudioSource>();
	}

	public override void OnInteract()
	{
		canInteract = false;
		AnimationClip clip;
		if (!isClosed)
		{
			isClosed = true;
			cabinetAnim.Play(closeClip.name);
			audioSource.PlayOneShot(closeSound);
			clip = closeClip;
		}
		else
		{
			isClosed = false;
			cabinetAnim.Play(openClip.name);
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
		cabinetAnim.Play(closeClip.name);
		audioSource.PlayOneShot(closeSound);
		StartCoroutine(InteractableAgain(closeClip.length));
	}

	public void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			Physics.IgnoreCollision(other, GetComponent<BoxCollider>(), true);
		}
	}

	public void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			Physics.IgnoreCollision(other, GetComponent<BoxCollider>(), false);
		}
	}
}

using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Door : Interactable
{
	public bool isClosed = true;

	public bool isLocked;

	public bool playhouseCantInteract;

	public bool noNoise;

	public AnimationClip closeClip;

	public AnimationClip openClip;

	public AnimationClip lockedClip;

	public AnimationClip breakClip;

	public AudioClip openSound;

	public AudioClip closeSound;

	public AudioClip lockedSound;

	public AudioClip unlockedSound;

	public AudioClip breakSound;

	internal Animation doorAnim;

	internal AudioSource audioSource;

	internal NavMeshObstacle navObstacle;

	public Vector3 loudDoorPos;

	public void Awake()
	{
		doorAnim = GetComponent<Animation>();
		audioSource = GetComponent<AudioSource>();
		navObstacle = GetComponent<NavMeshObstacle>();
		if (transform.childCount > 0)
		{
			loudDoorPos = transform.GetChild(0).position;
		}
		if (navObstacle != null && isClosed)
		{
			navObstacle.carving = false;
			navObstacle.carveOnlyStationary = true;
			navObstacle.enabled = false;
		}
	}

	public override void OnInteract()
	{
		if (isLocked)
		{
			canInteract = false;
			isClosed = true;
			doorAnim.Play(lockedClip.name);
			audioSource.PlayOneShot(lockedSound);
			StartCoroutine(InteractableAgain(lockedClip.length));
			return;
		}
		if (!isClosed)
		{
			Close();
		}
		else
		{
			Open();
		}
		if (PlayerPrefs.GetInt("LoudDoors", 0) == 1 && !noNoise)
		{
			NoisePoint.CreateNoisePoint(loudDoorPos, true, true);
		}
	}

	public void Open()
	{
		if (navObstacle != null)
		{
			navObstacle.carving = true;
			navObstacle.enabled = true;
		}
		canInteract = false;
		isClosed = false;
		doorAnim.Play(openClip.name);
		audioSource.PlayOneShot(openSound);
		StartCoroutine(InteractableAgain(openClip.length));
	}

	public void Close()
	{
		if (navObstacle != null)
		{
			navObstacle.carving = false;
			navObstacle.enabled = false;
		}
		canInteract = false;
		isClosed = true;
		doorAnim.Play(closeClip.name);
		audioSource.PlayOneShot(closeSound);
		StartCoroutine(InteractableAgain(closeClip.length));
	}

	public void Unlock()
	{
		if (navObstacle != null)
		{
			navObstacle.carving = true;
			navObstacle.enabled = true;
		}
		isClosed = false;
		canInteract = false;
		doorAnim.Play(openClip.name);
		audioSource.PlayOneShot(unlockedSound);
		StartCoroutine(InteractableAgain(openClip.length));
	}

	public void Break()
	{
		if (navObstacle != null)
		{
			navObstacle.carving = false;
			navObstacle.enabled = false;
		}
		canInteract = false;
		isClosed = false;
		doorAnim.Play(breakClip.name);
		audioSource.PlayOneShot(breakSound);
		Object.Destroy(GetComponent<BoxCollider>());
		Object.Destroy(this);
	}

	public IEnumerator InteractableAgain(float timeInSeconds)
	{
		yield return new WaitForSeconds(timeInSeconds);
		if (!playhouseCantInteract || isClosed)
		{
			canInteract = true;
		}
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

using UnityEngine;
using UnityEngine.UI;

public class BeartrapTrigger : MonoBehaviour
{
	public bool isTrapActive;

	public bool fallen;

	public float destroyTimer;

	public AudioClip stuckTrap;

	public AudioClip breakTrap;

	public AudioClip fallTrap;

	private void Start()
	{
		isTrapActive = false;
		destroyTimer = 30f;
	}

	private void Update()
	{
		if (destroyTimer > 0f)
		{
			destroyTimer -= Time.deltaTime;
			if (destroyTimer <= 0f)
			{
				Object.Destroy(gameObject);
			}
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (!fallen)
		{
			fallen = true;
			GetComponent<AudioSource>().PlayOneShot(fallTrap);
		}
	}

	public void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && !isTrapActive)
		{
			other.GetComponent<PlayerController>().stuckInTrap = true;
			isTrapActive = true;
			destroyTimer = 10000f;
			GetComponent<Animation>().Play("Beartrap");
			GetComponent<Rigidbody>().isKinematic = true;
			DaysController.Instance.bloodyDay4.SetActive(true);
			NoisePoint.CreateNoisePoint(transform.position, true);
			SoundEffects.Instance.PlaySound(stuckTrap);
			if (DaysController.Instance.currentDay <= 3)
			{
				DaysController.Instance.bloodyDay4.GetComponent<Image>().CrossFadeAlpha(1f, 0.2f, false);
				DaysController.Instance.bloodyDay4.GetComponent<Image>().CrossFadeAlpha(0f, 8f, false);
			}
		}
		else if ((bool)other.GetComponent<ObjectFalls>() && !other.GetComponent<ObjectFalls>().dontFall && !isTrapActive)
		{
			isTrapActive = true;
			destroyTimer = 10f;
			GetComponent<Animation>().Play("Beartrap");
			GetComponent<Rigidbody>().isKinematic = true;
			SoundEffects.Instance.PlaySound(stuckTrap);
			NoisePoint.CreateNoisePoint(transform.position, true);
		}
	}

	public void DestroyTrap()
	{
		PlayerController.Instance.stuckInTrap = false;
		SoundEffects.Instance.PlaySound(breakTrap);
		Object.Destroy(gameObject);
	}
}

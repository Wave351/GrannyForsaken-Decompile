using System.Collections;
using UnityEngine;

public class WindowJump : Interactable
{
	public GameObject player;

	public Camera jumpOut;

	public Camera jumpIn;

	public Transform jumpOutPos;

	public Transform jumpInPos;

	public bool jumpFromOut;

	public bool jumpFromIn;

	public BackyardTrigger backyardTrigger;

	public GameObject crosshairInteract;

	public AudioClip jumpInClip;

	public AudioClip jumpOutClip;

	private void Update()
	{
		canInteract = jumpFromIn || jumpFromOut;
	}

	public override void OnInteract()
	{
		base.OnInteract();
		if (jumpFromIn)
		{
			player.SetActive(false);
			jumpOut.gameObject.SetActive(true);
			jumpOut.GetComponent<Animation>().Play();
			player.transform.position = jumpOutPos.position;
			player.transform.rotation = jumpOutPos.rotation;
			backyardTrigger.fadeIn = true;
			jumpFromOut = true;
			jumpFromIn = false;
			canInteract = false;
			GetComponent<Animation>().Play();
			crosshairInteract.SetActive(false);
			GetComponent<AudioSource>().PlayOneShot(jumpOutClip);
			StartCoroutine(JumpShitFuckIhaetfuck());
		}
		else if (jumpFromOut)
		{
			player.SetActive(false);
			jumpIn.gameObject.SetActive(true);
			jumpIn.GetComponent<Animation>().Play();
			player.transform.position = jumpInPos.position;
			player.transform.rotation = jumpInPos.rotation;
			backyardTrigger.fadeIn = false;
			jumpFromOut = false;
			jumpFromIn = true;
			GetComponent<AudioSource>().PlayOneShot(jumpInClip);
			canInteract = false;
			GetComponent<Animation>().Play();
			crosshairInteract.SetActive(false);
			StartCoroutine(JumpShitFuckIhaetfuck());
		}
	}

	public IEnumerator JumpShitFuckIhaetfuck()
	{
		yield return new WaitForSeconds(1.25f);
		canInteract = true;
		jumpOut.gameObject.SetActive(false);
		jumpIn.gameObject.SetActive(false);
		player.gameObject.SetActive(true);
	}
}

using UnityEngine;

public class CameraPrison : Interactable
{
	public PrisonLocks prisonLocks;

	public bool beep;

	public float beepTimer;

	public MeshRenderer cameraSens;

	public Transform cameraBeepNoise;

	public GameObject brokenCamera;

	public Transform cameraBreakNoise;

	public GameObject camera;

	private void Update()
	{
		if (beep)
		{
			canInteract = false;
			beepTimer += Time.deltaTime * 1.1f;
			if (beepTimer < 1f)
			{
				cameraSens.material.color = Color.red;
				cameraSens.material.SetVector("_EmissionColor", Color.red);
			}
			if (beepTimer > 1f)
			{
				cameraSens.material.color = Color.green;
				cameraSens.material.SetVector("_EmissionColor", Color.green);
				if (!cameraSens.GetComponent<AudioSource>().isPlaying)
				{
					cameraSens.GetComponent<AudioSource>().Play();
					cameraSens.GetComponent<AudioSource>().pitch = Random.Range(0.9f, 1.1f);
					NoisePoint.CreateNoisePoint(cameraBeepNoise.position, true);
				}
			}
			if (beepTimer > 2f)
			{
				beepTimer = 0f;
			}
		}
		if (!prisonLocks.gameObject.activeSelf)
		{
			beep = false;
			beepTimer = 0f;
			cameraSens.material.color = Color.red;
			cameraSens.material.SetVector("_EmissionColor", Color.red);
		}
	}

	public override void OnInteract()
	{
		if (PlayerInventory.Instance.holdingItem == ItemType.Hammer)
		{
			prisonLocks.gameObject.SetActive(false);
			brokenCamera.gameObject.SetActive(true);
			NoisePoint.CreateNoisePoint(cameraBreakNoise.position, true);
			camera.gameObject.SetActive(false);
			canInteract = false;
		}
		else
		{
			GetComponent<ShowUIMessage>().ShowMessage();
		}
	}
}

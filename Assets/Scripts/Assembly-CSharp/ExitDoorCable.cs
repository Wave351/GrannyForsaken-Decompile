using UnityEngine;

public class ExitDoorCable : Interactable
{
	public AudioClip cutCableSound;

	public MeshRenderer powerLight;

	public GameObject cutCable;

	public Transform makeNoise;

	public override void OnInteract()
	{
		if (PlayerInventory.Instance.holdingItem == ItemType.CuttingPliers)
		{
			SoundEffects.Instance.PlaySound(cutCableSound);
			ExitDoor.Instance.powerCut1 = true;
			powerLight.material.color = Color.green;
			powerLight.material.SetVector("_EmissionColor", Color.green);
			cutCable.SetActive(true);
			if (PlayerPrefs.GetInt("HearMore", 0) == 1)
			{
				NoisePoint.CreateNoisePoint(makeNoise.position, true);
			}
			LockProgression.Instance.BreakLock();
			canInteract = false;
			gameObject.SetActive(false);
		}
		else
		{
			GetComponent<ShowUIMessage>().ShowMessage();
		}
	}
}

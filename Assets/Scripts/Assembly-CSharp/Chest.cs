using UnityEngine;

public class Chest : Interactable
{
	public AudioClip chestOpenSound;

	public Transform makeNoise;

	public override void OnInteract()
	{
		if (PlayerInventory.Instance.holdingItem == ItemType.ChestKey)
		{
			GetComponent<Animation>().Play();
			SoundEffects.Instance.PlaySound(chestOpenSound);
			if (PlayerPrefs.GetInt("HearMore", 0) == 1)
			{
				NoisePoint.CreateNoisePoint(makeNoise.position, true);
			}
			canInteract = false;
		}
		else
		{
			GetComponent<ShowUIMessage>().ShowMessage();
		}
	}
}

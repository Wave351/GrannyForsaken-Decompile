using UnityEngine;

public class Microwave : Interactable
{
	public AnimationClip openClip;

	public AudioClip microwaveOpens;

	public Transform microNoise;

	public override void OnInteract()
	{
		base.OnInteract();
		GetComponent<Animation>().Play(openClip.name);
		SoundEffects.Instance.PlaySound3D(microwaveOpens, transform.position);
		canInteract = false;
		if (PlayerPrefs.GetInt("HearMore", 0) == 1)
		{
			NoisePoint.CreateNoisePoint(microNoise.position, true);
		}
	}
}

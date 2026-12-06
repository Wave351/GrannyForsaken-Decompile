using UnityEngine;

public class BatteryLock : Interactable
{
	public GameObject batteryPlaced;

	public Animation batteryLock;

	public Animation batterySwitch;

	public AnimationClip switchNotOK;

	public AnimationClip switchOK;

	public override void OnInteract()
	{
		if (PlayerInventory.Instance.holdingItem == ItemType.Battery)
		{
			batteryPlaced.SetActive(true);
			PlayerInventory.Instance.holdingItem = ItemType.None;
			PlayerInventory.Instance.batteryHand.SetActive(false);
			ExitDoor.Instance.batteryPlaced = true;
			canInteract = false;
			batteryLock.Play();
			batterySwitch.Play(switchOK.name);
			LockProgression.Instance.BreakLock();
			if (PlayerPrefs.GetInt("HearMore", 0) == 1)
			{
				NoisePoint.CreateNoisePoint(transform.position, true);
			}
		}
		else
		{
			GetComponent<ShowUIMessage>().ShowMessage();
			batterySwitch.Play(switchNotOK.name);
		}
	}
}

using UnityEngine;

public class ExitDoor : MonoBehaviour
{
	public GameObject padlockCodeLock;

	public GameObject batteryLock;

	public bool plankRemove1;

	public bool plankRemove2;

	public bool padlockLockRemoved;

	public bool powerCut1;

	public bool powerCut2;

	public bool padlockCodeRemoved;

	public bool batteryPlaced;

	public bool doorUnlocked;

	public bool extraLocks;

	public bool padlockLockOnly;

	public bool batteryAndPadlockOnly;

	public bool playerEscaping;

	public static ExitDoor Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
		extraLocks = PlayerPrefs.GetInt("ExtraLocks", 0) == 1;
		batteryLock.SetActive(false);
		padlockCodeLock.SetActive(false);
		if (extraLocks)
		{
			extraLocks = true;
			batteryLock.SetActive(true);
			padlockCodeLock.SetActive(true);
		}
		else if (PlayerPrefs.GetInt("Diff", 0) == 1)
		{
			padlockLockOnly = true;
			padlockCodeLock.SetActive(true);
		}
		else if (PlayerPrefs.GetInt("Diff", 0) == 2)
		{
			batteryAndPadlockOnly = true;
			padlockCodeLock.SetActive(true);
			batteryLock.SetActive(true);
		}
	}

	private void Update()
	{
		if (extraLocks)
		{
			if (plankRemove1 && plankRemove2 && padlockLockRemoved && powerCut1 && powerCut2 && padlockCodeRemoved && batteryPlaced)
			{
				doorUnlocked = true;
			}
			return;
		}
		if (padlockLockOnly && plankRemove1 && plankRemove2 && padlockLockRemoved && powerCut1 && powerCut2 && padlockCodeRemoved)
		{
			doorUnlocked = true;
		}
		if (batteryAndPadlockOnly && plankRemove1 && plankRemove2 && padlockLockRemoved && powerCut1 && powerCut2 && padlockCodeRemoved && batteryPlaced)
		{
			doorUnlocked = true;
		}
		if (!padlockLockOnly && !batteryAndPadlockOnly && plankRemove1 && plankRemove2 && padlockLockRemoved && powerCut1 && powerCut2)
		{
			doorUnlocked = true;
		}
	}
}

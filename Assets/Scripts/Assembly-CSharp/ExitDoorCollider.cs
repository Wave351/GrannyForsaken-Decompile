using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ExitDoorCollider : Interactable
{
	public Image blackScreen;

	public AudioClip playerRuns;

	public override void OnInteract()
	{
		if (PlayerInventory.Instance.holdingItem == ItemType.MasterKey)
		{
			if (ExitDoor.Instance.doorUnlocked)
			{
				canInteract = false;
				ExitDoor.Instance.playerEscaping = true;
				blackScreen.gameObject.SetActive(true);
				blackScreen.color = Color.black;
				blackScreen.CrossFadeAlpha(0f, 0f, false);
				blackScreen.CrossFadeAlpha(1f, 0.2f, false);
				SoundEffects.Instance.PlaySound(playerRuns);
				StartCoroutine(PlayerRunning());
			}
		}
		else
		{
			GetComponent<ShowUIMessage>().ShowMessage();
		}
	}

	public IEnumerator PlayerRunning()
	{
		yield return new WaitForSeconds(5f);
		SceneManager.LoadScene("EndScene");
	}
}

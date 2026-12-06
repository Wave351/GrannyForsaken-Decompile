using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
	public float interactRange = 5f;

	public LayerMask interactLayer;

	public GameObject crosshair;

	public GameObject crosshairInteract;

	public PlayerInventory inventory;

	public PlayerController player;

	public float trapProgress;

	public void Update()
	{
		if (player.playerDead)
		{
			crosshair.SetActive(true);
			crosshairInteract.SetActive(false);
			return;
		}
		RaycastHit hit;
		if (!Physics.Raycast(transform.position, transform.forward, out hit, interactRange, interactLayer))
		{
			crosshair.SetActive(true);
			crosshairInteract.SetActive(false);
			DaysController.Instance.trapUI.SetActive(false);
			trapProgress = 0f;
			return;
		}
		Interactable interactable;
		if (hit.transform.TryGetComponent<Interactable>(out interactable) && interactable.canInteract)
		{
			crosshairInteract.SetActive(true);
			crosshair.SetActive(false);
			ShowUIMessage message;
			if (interactable.TryGetComponent<ShowUIMessage>(out message) && message.showOnLook)
			{
				message.ShowMessage();
			}
			if (Input.GetKeyDown(KeyCode.E))
			{
				interactable.Interact();
			}
		}
		else
		{
			crosshair.SetActive(true);
			crosshairInteract.SetActive(false);
		}
		if ((bool)hit.collider.gameObject.GetComponent<BeartrapTrigger>() && hit.collider.gameObject.GetComponent<BeartrapTrigger>().isTrapActive && PlayerController.Instance.stuckInTrap)
		{
			DaysController.Instance.trapUI.SetActive(true);
			DaysController.Instance.trapBar.fillAmount = trapProgress;
			if (Input.GetKey(KeyCode.F))
			{
				trapProgress += Time.deltaTime * 0.5f;
				if (trapProgress > 1f)
				{
					hit.collider.gameObject.GetComponent<BeartrapTrigger>().DestroyTrap();
				}
			}
			else
			{
				trapProgress -= Time.deltaTime * 0.5f;
				if (trapProgress < 0f)
				{
					trapProgress = 0f;
				}
			}
		}
		else
		{
			DaysController.Instance.trapUI.SetActive(false);
			trapProgress = 0f;
		}
	}
}

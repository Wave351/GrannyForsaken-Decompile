using UnityEngine;

public class Interactable : MonoBehaviour
{
	public bool canInteract = true;

	public void Interact()
	{
		if (canInteract)
		{
			OnInteract();
		}
	}

	public virtual void OnInteract()
	{
	}
}

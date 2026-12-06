using UnityEngine;

public class ItemInDrawer : MonoBehaviour
{
	public Transform drawer;

	private void Start()
	{
		transform.parent = drawer;
		transform.localPosition = new Vector3(0f, 0f, 0.2f);
	}
}

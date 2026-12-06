using UnityEngine;

public class FollowCameraNoBug : MonoBehaviour
{
	public Transform playerCamera;

	private void Update()
	{
		float y = playerCamera.localPosition.y;
		transform.localPosition = new Vector3(0f, y, 0f);
	}
}

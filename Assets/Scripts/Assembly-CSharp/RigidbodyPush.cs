using UnityEngine;

public class RigidbodyPush : MonoBehaviour
{
	public float pushPower = 2f;

	public void OnControllerColliderHit(ControllerColliderHit hit)
	{
		Rigidbody body = hit.collider.attachedRigidbody;
		if (body == null || body.isKinematic)
		{
			return;
		}
		if ((double)hit.moveDirection.y >= -0.3)
		{
			Vector3 dir = new Vector3(hit.moveDirection.x, 0f, hit.moveDirection.z);
			body.linearVelocity = dir * pushPower;
		}
	}
}

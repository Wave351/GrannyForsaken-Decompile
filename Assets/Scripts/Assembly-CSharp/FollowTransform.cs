using UnityEngine;

public class FollowTransform : MonoBehaviour
{
	private Vector3 vectOffset;

	private Vector3 localOffset;

	public GameObject goFollow;

	[SerializeField]
	private float speed = 3f;

	private void Start()
	{
		if (goFollow != null)
		{
			localOffset = goFollow.transform.InverseTransformPoint(transform.position);
		}
	}

	private void LateUpdate()
	{
		if (!(goFollow == null))
		{
			Vector3 target = goFollow.transform.TransformPoint(localOffset);
			transform.position = Vector3.Lerp(transform.position, target, Mathf.Clamp01(Time.deltaTime * speed * 100f));
			transform.rotation = Quaternion.Slerp(transform.rotation, goFollow.transform.rotation, Time.deltaTime * speed);
		}
	}
}

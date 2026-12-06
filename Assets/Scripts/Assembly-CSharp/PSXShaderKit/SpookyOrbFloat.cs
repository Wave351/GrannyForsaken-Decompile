using UnityEngine;

namespace PSXShaderKit
{
	public class SpookyOrbFloat : MonoBehaviour
	{
		[SerializeField]
		private float MinHeight;

		[SerializeField]
		private float MaxHeight;

		[SerializeField]
		private float RotationSpeed;

		private void Update()
		{
			float t = Mathf.Clamp01((Mathf.Sin(Time.time * 0.65f) + 1f) * 0.5f);
			Vector3 position = transform.position;
			transform.position = new Vector3(position.x, Mathf.Lerp(MinHeight, MaxHeight, t), transform.position.z);
			transform.Rotate(new Vector3(0f, RotationSpeed * Time.deltaTime, 0f));
		}
	}
}

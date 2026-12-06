using UnityEngine;

namespace PSXShaderKit
{
	public class PSXExample_CameraMovement : MonoBehaviour
	{
		public float speed = 0.5f;

		private void Start()
		{
		}

		private void Update()
		{
			transform.position += new Vector3(transform.forward.x, 0f, transform.forward.z) * Input.GetAxis("Vertical") * speed * Time.deltaTime;
			transform.position += new Vector3(transform.right.x, 0f, transform.right.z) * Input.GetAxis("Horizontal") * speed * Time.deltaTime;
		}
	}
}

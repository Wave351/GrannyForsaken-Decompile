using UnityEngine;

public class SlendrinaLooksPlayer : MonoBehaviour
{
	public GameObject player;

	private void Update()
	{
		Vector3 p = player.transform.position;
		Vector3 s = transform.position;
		Vector3 dir = new Vector3(p.x - s.x, 0f, p.z - s.z);
		transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
	}
}

using System.Collections;
using UnityEngine;

public class CarBumperFalls : MonoBehaviour
{
	public bool falls;

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && !falls)
		{
			GetComponent<Rigidbody>().isKinematic = false;
			falls = true;
			StartCoroutine(destory());
		}
	}

	public IEnumerator destory()
	{
		yield return new WaitForSeconds(10f);
		Object.Destroy(gameObject);
	}
}

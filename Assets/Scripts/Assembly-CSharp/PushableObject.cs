using System.Collections;
using UnityEngine;

public class PushableObject : MonoBehaviour
{
	public ObjectFalls objectFalls;

	private Vector3 spawnPos;

	private Quaternion spawnRot;

	private Rigidbody rb;

	private void Awake()
	{
		spawnPos = transform.position;
		spawnRot = transform.rotation;
		rb = GetComponent<Rigidbody>();
	}

	private void OnEnable()
	{
		if (objectFalls != null)
		{
			ObjectFalls obj = objectFalls;
			obj.OnFall = (System.Action)System.Delegate.Combine(obj.OnFall, new System.Action(ResetObject));
		}
	}

	private void OnDisable()
	{
		if (objectFalls != null)
		{
			ObjectFalls obj = objectFalls;
			obj.OnFall = (System.Action)System.Delegate.Remove(obj.OnFall, new System.Action(ResetObject));
		}
	}

	private void OnDestroy()
	{
		if (objectFalls != null)
		{
			ObjectFalls obj = objectFalls;
			obj.OnFall = (System.Action)System.Delegate.Remove(obj.OnFall, new System.Action(ResetObject));
		}
	}

	public void ResetObject()
	{
		if (objectFalls != null)
		{
			objectFalls.dontFall = true;
		}
		StartCoroutine(ResetObjectAfterDelay(15f));
	}

	public IEnumerator ResetObjectAfterDelay(float delay)
	{
		yield return new WaitForSeconds(delay);
		if (rb != null)
		{
			rb.isKinematic = true;
			rb.linearVelocity = Vector3.zero;
			rb.angularVelocity = Vector3.zero;
			rb.Sleep();
		}
		transform.position = spawnPos;
		transform.rotation = spawnRot;
		yield return new WaitForFixedUpdate();
		if (rb != null)
		{
			rb.isKinematic = false;
		}
		if (objectFalls != null)
		{
			objectFalls.dontFall = false;
		}
	}
}

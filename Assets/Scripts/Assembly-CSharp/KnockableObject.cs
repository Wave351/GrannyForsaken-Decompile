using System.Collections;
using UnityEngine;

public class KnockableObject : MonoBehaviour
{
	public ObjectFalls objectFalls;

	public bool fallen;

	private Rigidbody rb;

	private Vector3 spawnPos;

	private Quaternion spawnRot;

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

	public void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && !fallen)
		{
			fallen = true;
			if (rb != null)
			{
				rb.isKinematic = false;
			}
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
		transform.position = spawnPos;
		transform.rotation = spawnRot;
		if (rb != null)
		{
			rb.isKinematic = true;
		}
		if (objectFalls != null)
		{
			objectFalls.dontFall = false;
		}
		fallen = false;
	}
}

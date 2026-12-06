using System;
using UnityEngine;

[Serializable]
public class EnemyEye : MonoBehaviour
{
	public LayerMask layerMask;

	public Transform myTransform;

	public Transform target;

	public PlayerController player;

	public Camera cam;

	public GameObject enemy;

	public float seeRange;

	public virtual void Start()
	{
		seeRange = 300f;
		cam = GetComponent<Camera>();
		switch (PlayerPrefs.GetInt("Diff", 1))
		{
		case 0:
			cam.fieldOfView = 135f;
			break;
		case 1:
			cam.fieldOfView = 145f;
			break;
		case 2:
			cam.fieldOfView = 155f;
			break;
		case 3:
		case 4:
			cam.fieldOfView = 179f;
			break;
		}
	}

	public virtual void Update()
	{
		Vector3 viewport = cam.WorldToViewportPoint(target.position);
		float sqrDistance = (target.position - myTransform.position).sqrMagnitude;
		RaycastHit hit;
		if (!Physics.Linecast(myTransform.position, target.position, out hit, layerMask))
		{
			return;
		}
		if (!player.isCrouching)
		{
			switch (PlayerPrefs.GetInt("Diff", 1))
			{
			case 0:
				seeRange = 300f;
				break;
			case 1:
				seeRange = 400f;
				break;
			case 2:
				seeRange = 500f;
				break;
			case 3:
				seeRange = 600f;
				break;
			case 4:
				seeRange = 700f;
				break;
			}
		}
		else
		{
			switch (PlayerPrefs.GetInt("Diff", 1))
			{
			case 0:
				seeRange = 100f;
				break;
			case 1:
				seeRange = 150f;
				break;
			case 2:
				seeRange = 200f;
				break;
			case 3:
				seeRange = 250f;
				break;
			case 4:
				seeRange = 300f;
				break;
			}
		}
		if (hit.collider.gameObject.name == target.name)
		{
			if (sqrDistance >= seeRange)
			{
				return;
			}
			EnemyAI enemyAI = (EnemyAI)enemy.GetComponent(typeof(EnemyAI));
			if (enemyAI.playerUnder)
			{
				return;
			}
			if (viewport.z > 0f && viewport.x > 0f && viewport.x < 1f && viewport.y > 0f && viewport.y < 1f)
			{
				((EnemyAI)enemy.GetComponent(typeof(EnemyAI))).seePlayer = true;
			}
			else
			{
				((EnemyAI)enemy.GetComponent(typeof(EnemyAI))).seePlayer = false;
			}
		}
		else
		{
			((EnemyAI)enemy.GetComponent(typeof(EnemyAI))).seePlayer = false;
		}
	}
}

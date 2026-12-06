using UnityEngine;
using UnityEngine.AI;

public class GrannyAI : EnemyAI
{
	public Transform noisePoint;

	public void Awake()
	{
		respawnEnemy.Respawn(this);
	}

	public void FixedUpdate()
	{
		if (seeTimer > 0f)
		{
			NoisePoint.ClearNoisePoints();
		}
	}

	public override void HandleHearing()
	{
		if (target == null)
		{
			NewNav();
		}
		if ((bool)GameObject.Find("NoisePoint"))
		{
			noisePoint = GameObject.Find("NoisePoint").transform;
		}
		if (noisePoint == null || seeTimer > 0f)
		{
			return;
		}
		if (target != noisePoint)
		{
			target = noisePoint;
			searchTimer = 0f;
		}
		hearsObject = true;
		NavMeshHit hit;
		if (!NavMesh.SamplePosition(noisePoint.position, out hit, 0.02f, -1))
		{
			NavMeshHit near;
			if (NavMesh.SamplePosition(noisePoint.position, out near, 5f, -1))
			{
				noisePoint.transform.position = near.position;
			}
		}
		target = noisePoint;
		if (searchTimer < 1f && Vector3.Distance(transform.position, target.position) < 2.5f && searchTimer <= 0f)
		{
			searchTimer = 0.01f;
		}
	}
}

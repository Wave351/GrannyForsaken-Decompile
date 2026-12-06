using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class RespawnEnemy : MonoBehaviour
{
	public void Respawn(EnemyAI enemy)
	{
		if (!(enemy == null))
		{
			StartCoroutine(RespawnRoutine(enemy));
		}
	}

	private IEnumerator RespawnRoutine(EnemyAI enemy)
	{
		enemy.gameObject.SetActive(false);
		yield return null;
		Transform spawn = enemy.startPositions[Random.Range(0, enemy.startPositions.Length)];
		Vector3 position = spawn.position;
		NavMeshHit hit;
		if (NavMesh.SamplePosition(position, out hit, 2f, -1))
		{
			position = hit.position;
		}
		enemy.transform.position = position;
		enemy.transform.rotation = spawn.rotation;
		if (enemy.agent != null)
		{
			enemy.agent.enabled = false;
			enemy.agent.Warp(position);
			enemy.agent.enabled = true;
		}
		enemy.gameObject.SetActive(true);
		enemy.ResetState();
		enemy.NewNav();
	}
}

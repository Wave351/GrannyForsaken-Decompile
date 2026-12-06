using UnityEngine;

public class UnderTrigger : MonoBehaviour
{
	public void OnTriggerEnter(Collider other)
	{
		if (!other.CompareTag("Player") || !PlayerController.Instance.isCrouching)
		{
			return;
		}
		EnemyAI[] enemies = Object.FindObjectsByType<EnemyAI>(FindObjectsSortMode.None);
		for (int i = 0; i < enemies.Length; i++)
		{
			enemies[i].playerUnder = true;
			enemies[i].playerLastSeenPos = other.transform.position;
			if (enemies[i].chaseTimer > 3f)
			{
				enemies[i].chaseTimer = 3f;
			}
		}
	}

	public void OnTriggerExit(Collider other)
	{
		if (!other.CompareTag("Player"))
		{
			return;
		}
		EnemyAI[] enemies = Object.FindObjectsByType<EnemyAI>(FindObjectsSortMode.None);
		for (int i = 0; i < enemies.Length; i++)
		{
			enemies[i].playerUnder = false;
			enemies[i].playerLastSeenPos = Vector3.zero;
		}
	}
}

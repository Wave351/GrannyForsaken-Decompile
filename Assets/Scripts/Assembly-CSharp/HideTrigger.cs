using UnityEngine;

public class HideTrigger : MonoBehaviour
{
	public void OnTriggerEnter(Collider other)
	{
		if (!other.CompareTag("Player"))
		{
			return;
		}
		EnemyAI[] enemies = Object.FindObjectsByType<EnemyAI>(FindObjectsSortMode.None);
		for (int i = 0; i < enemies.Length; i++)
		{
			if (enemies[i].chaseTimer > 3f)
			{
				enemies[i].chaseTimer = 3f;
			}
		}
	}
}

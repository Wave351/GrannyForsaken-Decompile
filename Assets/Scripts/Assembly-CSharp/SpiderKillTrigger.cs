using UnityEngine;

public class SpiderKillTrigger : MonoBehaviour
{
	public SpiderAi spider;

	private void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("Player") && !spider.eatMeat)
		{
			spider.killPlayer = true;
		}
	}
}

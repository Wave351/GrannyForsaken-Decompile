using UnityEngine;

public class DestroyItself : MonoBehaviour
{
	public float timerDestroy = 10f;

	private void Update()
	{
		timerDestroy -= Time.deltaTime;
		if (timerDestroy <= 0f)
		{
			Object.Destroy(gameObject);
		}
	}
}

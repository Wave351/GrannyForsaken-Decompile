using UnityEngine;

public class Screwplate : MonoBehaviour
{
	public int screwsRequired = 4;

	public int screwsDone;

	public void Unscrew()
	{
		screwsDone++;
		if (screwsDone >= screwsRequired)
		{
			GetComponent<Rigidbody>().isKinematic = false;
		}
	}
}

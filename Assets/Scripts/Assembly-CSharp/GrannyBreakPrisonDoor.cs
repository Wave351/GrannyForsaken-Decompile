using UnityEngine;

public class GrannyBreakPrisonDoor : MonoBehaviour
{
	public Animation prisonDoor;

	public PrisonLocks prisonLocks;

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Granny" && prisonLocks.isClosed)
		{
			prisonDoor.Play("PrisonDoorBreak");
			GameObject.Find("GrannyParent").GetComponent<GrannyAI>().seeTimer = 10f;
			prisonLocks.isClosed = false;
			prisonLocks.gameObject.SetActive(false);
		}
	}
}

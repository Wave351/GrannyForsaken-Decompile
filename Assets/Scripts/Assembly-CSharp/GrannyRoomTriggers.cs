using UnityEngine;

public class GrannyRoomTriggers : MonoBehaviour
{
	public RoomType roomType;

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Granny")
		{
			GameObject.Find("GrannyParent").GetComponent<GrannyAI>().room = roomType;
		}
		if (other.gameObject.tag == "Player")
		{
			GameObject.Find("GrannyParent").GetComponent<GrannyAI>().playerRoom = roomType;
		}
	}
}

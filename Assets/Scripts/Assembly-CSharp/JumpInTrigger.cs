using UnityEngine;

public class JumpInTrigger : MonoBehaviour
{
	public WindowJump windowJump;

	public void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			windowJump.jumpFromIn = false;
			windowJump.jumpFromOut = true;
		}
	}

	public void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			windowJump.jumpFromIn = false;
			windowJump.jumpFromOut = false;
		}
	}
}

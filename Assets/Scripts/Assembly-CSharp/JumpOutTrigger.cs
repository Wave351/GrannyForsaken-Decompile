using UnityEngine;

public class JumpOutTrigger : MonoBehaviour
{
	public WindowJump windowJump;

	public void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			windowJump.jumpFromOut = false;
			windowJump.jumpFromIn = true;
		}
	}

	public void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			windowJump.jumpFromOut = false;
			windowJump.jumpFromIn = false;
		}
	}
}

using UnityEngine;
using UnityEngine.AI;

public class SpiderAi : MonoBehaviour
{
	public Transform player;

	public Transform meatPlate;

	public GameObject meat;

	public Transform home;

	public NavMeshAgent agent;

	public Animation animSpider;

	public bool killPlayer;

	public bool eatMeat;

	public float timer;

	public Quaternion rot;

	private void Start()
	{
		rot = transform.rotation;
	}

	private void Update()
	{
		if (eatMeat)
		{
			agent.SetDestination(meatPlate.position);
			agent.speed = 20f;
			animSpider["SpiderWalk"].speed = 2.5f;
			if (agent.remainingDistance < 0.5f)
			{
				timer += Time.deltaTime;
				if (timer > 10f)
				{
					timer = 0f;
					meat.SetActive(false);
					eatMeat = false;
				}
			}
		}
		if (killPlayer)
		{
			agent.SetDestination(player.position);
			agent.speed = 20f;
			animSpider["SpiderWalk"].speed = 2.5f;
			if (Vector3.Distance(player.position, transform.position) < 4f)
			{
				animSpider.CrossFade("SpiderBite");
				player.GetComponent<PlayerController>().fallTimer = 5f;
				killPlayer = false;
				enabled = false;
			}
		}
		animSpider.CrossFade((agent.velocity == Vector3.zero) ? "SpiderIdle" : "SpiderWalk");
		if (!eatMeat && !killPlayer)
		{
			agent.SetDestination(home.position);
			agent.speed = 20f;
			animSpider["SpiderWalk"].speed = 2.5f;
			if (agent.remainingDistance < 0.5f)
			{
				transform.rotation = rot;
			}
		}
	}

	private void OnDisable()
	{
		killPlayer = false;
		if (agent != null && home != null)
		{
			agent.SetDestination(home.position);
		}
	}
}

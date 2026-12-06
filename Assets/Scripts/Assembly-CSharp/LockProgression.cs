using UnityEngine;

public class LockProgression : MonoBehaviour
{
	public int stage;

	public bool cookedLilBro;

	public float timer;

	public int lockBroke;

	public GrannyAI granny;

	public static LockProgression Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
	}

	private void Update()
	{
		if (timer > 0f)
		{
			timer -= Time.deltaTime;
		}
		else
		{
			lockBroke = 0;
			if (!cookedLilBro)
			{
				stage = 0;
			}
		}
		if (stage == 5 && !PlayerController.Instance.playerDead)
		{
			granny.noiseAgression = 10f;
			granny.tooFast = true;
		}
		else
		{
			granny.tooFast = false;
		}
	}

	public void BreakLock()
	{
		if (PlayerPrefs.GetInt("Diff", 1) > 1)
		{
			if (timer <= 0f || lockBroke < 2)
			{
				stage++;
				lockBroke++;
				timer = 20f;
				GameObject.Find("GrannyParent").GetComponent<GrannyAI>().lockSpeed += 0.5f;
			}
			else
			{
				cookedLilBro = true;
				stage = 5;
			}
		}
	}
}

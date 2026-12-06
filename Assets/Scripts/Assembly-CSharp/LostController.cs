using UnityEngine;

[DefaultExecutionOrder(-100)]
public class LostController : MonoBehaviour
{
	public AudioSource[] lostSounds;

	public PlayerController player;

	public EnemyAI granny;

	public ItemSpawner itemSpawner;

	public void Awake()
	{
		PlayerPrefs.SetInt("Vanilla", 0);
		PlayerPrefs.SetInt("Darker", 1);
		for (int i = 0; i < lostSounds.Length; i++)
		{
			lostSounds[i].mute = true;
		}
		player.lostMode = true;
		granny.lostMode = true;
		itemSpawner.lostMode = true;
	}

	public void Start()
	{
	}
}

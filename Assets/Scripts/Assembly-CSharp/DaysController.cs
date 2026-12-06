using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DaysController : MonoBehaviour
{
	public static DaysController Instance;

	public int currentDay;

	public GrannyAI granny;

	public Image blackScreen;

	public TextMeshProUGUI gameOverText;

	public TextMeshProUGUI dayText;

	public Animation playerInBed;

	public AnimationClip playerInBed1;

	public AnimationClip playerInBed2;

	public AnimationClip playerInBed3;

	public GameObject player;

	public AudioClip newDaySound;

	public AudioClip wakingUpSound;

	public GameObject bloodScreenNy;

	public Transform playerStartPos;

	public bool canSkip;

	public GameObject gameOver;

	public GameObject gameOverCam1;

	public GameObject gameOverCam2;

	public Transform grannyGameOverPos;

	public GameObject grannyEats;

	public GameObject bloodyDay4;

	public GameObject bloodyBedDay4;

	public Door smallDoorBasement;

	public GameObject staminaUI;

	public BackyardTrigger backyardTrigger;

	public GameObject trapUI;

	public Image trapBar;

	public Image nightVisScreen;

	public WindowJump windowJump;

	private FloatParameter V;

	public SpiderAi spider;

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		if (PlayerPrefs.GetInt("OneDay", 0) == 1)
		{
			currentDay = 4;
			bloodyBedDay4.SetActive(true);
			bloodyDay4.SetActive(true);
		}
		if (PlayerPrefs.GetInt("Vanilla", 0) == 1)
		{
			granny.pp.profile.GetSetting<VHS>().enabled.value = false;
			granny.pp.profile.GetSetting<Grain>().enabled.value = false;
			granny.pp.profile.GetSetting<ChromaticAberration>().enabled.value = false;
			ColorGrading colorGrading;
			if (granny.pp.profile.TryGetSettings<ColorGrading>(out colorGrading))
			{
				colorGrading.saturation.overrideState = true;
				colorGrading.saturation.value = 0f;
			}
			GameObject.Find("Recording").SetActive(false);
			player.GetComponent<PlayerController>().noZoom = true;
		}
		StartCoroutine(NewDay());
	}

	private void Update()
	{
		if (canSkip && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.B)))
		{
			canSkip = false;
			Time.timeScale = 10f;
		}
	}

	public IEnumerator NewDay()
	{
		dayText.gameObject.SetActive(true);
		dayText.CrossFadeAlpha(0f, 0f, false);
		blackScreen.CrossFadeAlpha(1f, 0f, false);
		blackScreen.gameObject.SetActive(true);
		granny.enabled = false;
		spider.enabled = false;
		windowJump.jumpFromIn = false;
		windowJump.jumpFromOut = false;
		backyardTrigger.fadeIn = false;
		BeartrapTrigger[] traps = Object.FindObjectsByType<BeartrapTrigger>(FindObjectsSortMode.None);
		for (int i = 0; i < traps.Length; i++)
		{
			traps[i].destroyTimer = 1f;
		}
		if (PlayerController.Instance != null)
		{
			PlayerController.Instance.playerCamera.GetComponent<Camera>().fieldOfView = PlayerController.Instance.cameraMaxFOV;
		}
		yield return new WaitForSeconds(1f);
		currentDay++;
		nightVisScreen.gameObject.SetActive(false);
		ColorGrading colorGrading;
		if (granny.pp.profile.TryGetSettings<ColorGrading>(out colorGrading))
		{
			colorGrading.colorFilter.value = new Color(1f, 1f, 1f, 1f);
		}
		if (currentDay == 4)
		{
			bloodyBedDay4.SetActive(true);
			bloodyDay4.SetActive(true);
			bloodyDay4.GetComponent<Image>().CrossFadeAlpha(128f, 0.2f, false);
		}
		if (currentDay < 6)
		{
			if (currentDay > 1)
			{
				Door[] doors = Object.FindObjectsByType<Door>(FindObjectsSortMode.None);
				for (int j = 0; j < doors.Length; j++)
				{
					doors[j].Close();
				}
				Drawer[] drawers = Object.FindObjectsByType<Drawer>(FindObjectsSortMode.None);
				for (int k = 0; k < drawers.Length; k++)
				{
					drawers[k].Close();
				}
				Cabinet[] cabinets = Object.FindObjectsByType<Cabinet>(FindObjectsSortMode.None);
				for (int l = 0; l < cabinets.Length; l++)
				{
					cabinets[l].Close();
				}
			}
			ColorGrading colorGrading2;
			if (granny.pp.profile.TryGetSettings<ColorGrading>(out colorGrading2))
			{
				colorGrading2.colorFilter.value = new Color(1f, 1f, 1f, 1f);
			}
			canSkip = true;
			dayText.text = "Day " + currentDay;
			dayText.CrossFadeAlpha(1f, 1f, false);
			playerInBed.GetComponent<AudioSource>().PlayOneShot(newDaySound);
			yield return new WaitForSeconds(3f);
			dayText.CrossFadeAlpha(0f, 1f, false);
			yield return new WaitForSeconds(1f);
			dayText.gameObject.SetActive(false);
			blackScreen.CrossFadeAlpha(0f, 1f, false);
			playerInBed.GetComponent<AudioSource>().PlayOneShot(wakingUpSound);
			if (currentDay == 1)
			{
				playerInBed.Play(playerInBed1.name);
			}
			if (currentDay == 2)
			{
				playerInBed.Play(playerInBed2.name);
			}
			if (currentDay >= 3)
			{
				playerInBed.Play(playerInBed3.name);
			}
			yield return new WaitForSeconds(1f);
			blackScreen.gameObject.SetActive(false);
			yield return new WaitForSeconds(10f);
			canSkip = false;
			player.SetActive(true);
			playerInBed.gameObject.SetActive(false);
			player.GetComponent<PlayerController>().playerDead = false;
			player.GetComponent<PlayerController>().stuckInTrap = false;
			player.GetComponent<PlayerController>().stress = 0f;
			granny.enabled = true;
			spider.enabled = true;
			spider.killPlayer = false;
			spider.eatMeat = false;
			granny.room = (RoomType)1;
			granny.playerRoom = (RoomType)2;
			Time.timeScale = 1f;
			yield break;
		}
		player.SetActive(false);
		playerInBed.gameObject.SetActive(false);
		gameOver.SetActive(true);
		blackScreen.CrossFadeAlpha(1f, 0f, false);
		granny.ambience.mute = true;
		if (smallDoorBasement != null)
		{
			smallDoorBasement.Open();
		}
		yield return new WaitForSeconds(0.5f);
		blackScreen.CrossFadeAlpha(0f, 0.2f, false);
		granny.GetComponent<NavMeshAgent>().enabled = false;
		granny.transform.position = grannyGameOverPos.position;
		granny.transform.rotation = grannyGameOverPos.rotation;
		granny.anim.transform.rotation = grannyGameOverPos.rotation;
		granny.gameObject.SetActive(true);
		granny.enabled = false;
		spider.enabled = false;
		gameOverCam1.SetActive(true);
		yield return new WaitForSeconds(6f);
		blackScreen.CrossFadeAlpha(1f, 0.3f, false);
		yield return new WaitForSeconds(0.3f);
		blackScreen.CrossFadeAlpha(0f, 0.6f, false);
		gameOverCam1.SetActive(false);
		gameOverCam2.SetActive(true);
		yield return new WaitForSeconds(8f);
		grannyEats.SetActive(true);
		grannyEats.transform.Find("GrannyEndScene").GetComponent<Animation>().Play();
		gameOverCam2.GetComponent<AudioSource>().Stop();
		yield return new WaitForSeconds(1.3f);
		blackScreen.CrossFadeAlpha(1f, 0.2f, false);
		yield return new WaitForSeconds(0.2f);
		gameOverText.CrossFadeAlpha(1f, 0.1f, false);
		gameOverText.enabled = true;
		yield return new WaitForSeconds(5f);
		gameOverText.CrossFadeAlpha(0f, 2f, false);
		yield return new WaitForSeconds(4f);
		gameOverText.enabled = false;
		yield return new WaitForSeconds(0.2f);
		SceneManager.LoadScene("Menu");
	}

	public IEnumerator EndDay()
	{
		yield return new WaitForSeconds(3f);
		blackScreen.CrossFadeAlpha(0f, 0f, false);
		blackScreen.gameObject.SetActive(true);
		blackScreen.CrossFadeAlpha(1f, 1f, false);
		yield return new WaitForSeconds(1f);
		if ((bool)GameObject.Find("PlayerRagdoll(Clone)"))
		{
			Object.Destroy(GameObject.Find("PlayerRagdoll(Clone)"));
		}
		playerInBed.gameObject.SetActive(true);
		bloodScreenNy.SetActive(false);
		player.transform.position = playerStartPos.position;
		player.transform.rotation = playerStartPos.rotation;
		PlayerController controller = player.GetComponent<PlayerController>();
		controller.xRotation = 0f;
		player.GetComponent<PlayerController>().takingFallDamage = false;
		player.GetComponent<PlayerController>().fallTimer = 0f;
		player.GetComponent<PlayerController>().stamina = 100f;
		player.GetComponent<PlayerController>().stress = 0f;
		player.GetComponent<PlayerController>().stuckInTrap = false;
		staminaUI.SetActive(true);
		staminaUI.GetComponent<CanvasGroup>().alpha = 0f;
		trapUI.SetActive(false);
		granny.respawnEnemy.Respawn(granny);
		granny.chaseMusic.volume = 0f;
		granny.stareFuckTime = false;
		granny.noiseAgression = 0f;
		granny.noiseTimer = 0f;
		granny.enabled = false;
		spider.enabled = false;
		granny.room = (RoomType)1;
		granny.playerRoom = (RoomType)2;
		StartCoroutine(NewDay());
	}

	public IEnumerator EndDayUnder()
	{
		blackScreen.CrossFadeAlpha(0f, 0f, false);
		blackScreen.gameObject.SetActive(true);
		blackScreen.CrossFadeAlpha(1f, 0.2f, false);
		yield return new WaitForSeconds(1f);
		PlayerInventory.Instance.DropItems();
		yield return new WaitForSeconds(2f);
		granny.noiseTimer = 0f;
		granny.noiseAgression = 0f;
		granny.room = (RoomType)1;
		granny.playerRoom = (RoomType)2;
		playerInBed.gameObject.SetActive(true);
		player.SetActive(false);
		bloodScreenNy.SetActive(false);
		player.transform.position = playerStartPos.position;
		player.transform.rotation = playerStartPos.rotation;
		PlayerController controller = player.GetComponent<PlayerController>();
		controller.xRotation = 0f;
		player.GetComponent<PlayerController>().takingFallDamage = false;
		player.GetComponent<PlayerController>().fallTimer = 0f;
		player.GetComponent<PlayerController>().stamina = 100f;
		player.GetComponent<PlayerController>().stress = 0f;
		player.GetComponent<PlayerController>().stuckInTrap = false;
		staminaUI.SetActive(true);
		staminaUI.GetComponent<CanvasGroup>().alpha = 0f;
		if (player.GetComponent<PlayerController>().isCrouching)
		{
			player.GetComponent<PlayerController>().isCrouching = false;
			player.GetComponent<PlayerController>().crouchAnim.CrossFade(player.GetComponent<PlayerController>().unCrouchClip.name);
			player.GetComponent<PlayerController>().crouchAnim[player.GetComponent<PlayerController>().unCrouchClip.name].speed = 100f;
		}
		granny.respawnEnemy.Respawn(granny);
		granny.chaseMusic.volume = 0f;
		granny.enabled = false;
		spider.enabled = false;
		granny.room = (RoomType)1;
		granny.playerRoom = (RoomType)2;
		StartCoroutine(NewDay());
	}
}

using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering.PostProcessing;
using com.ootii.Actors.BoneControllers;

public class EnemyAI : MonoBehaviour
{
	public NavMeshAgent agent;

	public Animation anim;

	public Transform target;

	public GameObject player;

	public Transform playerHead;

	public Transform playerCamera;

	public AudioSource chaseMusic;

	public AudioSource ambience;

	public BoneController boneController;

	public Transform enemyHeadPos;

	public AnimationClip idleAnim;

	public AnimationClip walkAnim;

	public AnimationClip huntWalkAnim;

	public AnimationClip attackAnim;

	public AnimationClip searchAnim;

	public AnimationClip lookBedAnim;

	public AnimationClip lookTableAnim;

	public Transform[] navs;

	public float idleTimer;

	public float searchTimer;

	public float lookTableTimer;

	public float lookBedTimer;

	public float seeTimer;

	public bool seePlayer;

	public float walkSpeed;

	public float chaseSpeed;

	public float walkAnimSpeed;

	public float chaseAnimSpeed;

	public float attackDistance = 2f;

	public float chaseTimer;

	public float doorTimer;

	public float lookUnderTimer;

	public bool lastSeenPlayer;

	public bool seeDoor;

	public bool hearsObject;

	public bool playerUnder;

	public Vector3 playerLastSeenPos;

	public float hitStrength = 10f;

	public Transform[] startPositions;

	public AudioClip lookBedSound;

	public EnemyVoiceLines enemyVoiceLines;

	public RespawnEnemy respawnEnemy;

	public bool stareMode;

	public float stareTimer;

	public float startStareTimer;

	public RoomType room;

	public RoomType playerRoom;

	public Transform redBedroomHiding;

	public Transform bathroomHiding;

	public Transform hallwayHiding;

	public Transform closetHiding;

	public Transform basementHiding;

	public bool searchingNoise;

	public bool stareFuckTime;

	public MeshRenderer mouth;

	public float noiseAgression;

	public float noiseTimer;

	public float lockSpeed;

	public PostProcessVolume pp;

	public float noiseAggressionCap;

	public bool tooFast;

	public bool paintingDone;

	public Transform paintingWaypoint;

	public GameObject paintingKey;

	public AudioSource heartbeatLoop;

	private Color targetEyeColor = Color.white;

	private Color targetPPColor = Color.white;

	private float colorLerpSpeed = 3f;

	private float targetHeartbeatVolume;

	private float targetHeartbeatPitch = 1f;

	public GameObject playerLastSeenPosGO;

	public bool smarter;

	public float trapTimer;

	public float trapDropTimer;

	public bool setsTrap;

	public GameObject beartrap;

	public Transform beartrapSP;

	public bool runConfusePlayer;

	public bool lostMode;

	public void Start()
	{
		walkSpeed = 3f;
		walkAnimSpeed = 1.7f;
		switch (PlayerPrefs.GetInt("Diff", 1))
		{
		case 0:
			chaseSpeed = 5f;
			chaseTimer = 3f;
			chaseAnimSpeed = 2.3f;
			noiseAggressionCap = 8f;
			break;
		case 2:
			chaseSpeed = 7.9f;
			chaseTimer = 6f;
			chaseAnimSpeed = 4f;
			noiseAggressionCap = 5f;
			break;
		case 3:
			chaseSpeed = 11.5f;
			chaseTimer = 7f;
			chaseAnimSpeed = 5.6f;
			noiseAggressionCap = 4f;
			break;
		case 4:
			chaseSpeed = 16.5f;
			chaseTimer = 8f;
			chaseAnimSpeed = 7.8f;
			noiseAggressionCap = 3f;
			break;
		default:
			chaseSpeed = 6.3f;
			chaseTimer = 5f;
			chaseAnimSpeed = 3.2f;
			noiseAggressionCap = 6f;
			break;
		}
		if (boneController != null && playerHead != null)
		{
			boneController.GetMotor<LookAtMotor>().TargetTransform = playerHead.transform;
		}
		startStareTimer = Random.Range(30, 90);
		playerLastSeenPosGO = new GameObject("PlayerLastSeenPos");
		smarter = PlayerPrefs.GetInt("Smarter", 0) == 1;
		if (PlayerPrefs.GetInt("Stalker", 0) == 1)
		{
			chaseMusic.mute = true;
		}
	}

	public void Update()
	{
		if (player.GetComponent<PlayerController>().playerDead)
		{
			boneController.enabled = false;
			agent.speed = 0f;
			return;
		}
		if (lostMode)
		{
			walkSpeed = 1.5f;
			walkAnimSpeed = 1f;
		}
		if (seePlayer)
		{
			seeTimer = chaseTimer;
			idleTimer = 0f;
			searchTimer = 0f;
			lastSeenPlayer = true;
		}
		else
		{
			seeTimer -= Time.deltaTime;
		}
		if (seeTimer > 0f)
		{
			HandleChase();
		}
		else
		{
			chaseMusic.volume -= Time.deltaTime * 0.25f;
			if (ambience.volume < 0.5f)
			{
				ambience.volume += Time.deltaTime * 0.25f;
			}
			if (lastSeenPlayer)
			{
				lastSeenPlayer = false;
				searchTimer = 0.01f;
			}
			if (searchTimer > 0f)
			{
				HandleSearching();
			}
			else
			{
				HandlePatrol();
			}
		}
		if (startStareTimer <= 0f)
		{
			stareMode = true;
		}
		playerLastSeenPosGO.transform.position = playerLastSeenPos;
		HandleDoors();
		HandleSpeed();
		HandleHearing();
		HandleHeadMotors();
		HandleAnimations();
		if (setsTrap)
		{
			if (seeTimer <= 0f && !hearsObject && searchTimer <= 0f)
			{
				trapTimer += Time.deltaTime;
				if (trapTimer >= trapDropTimer)
				{
					setsTrap = false;
					trapTimer = 0f;
					Object.Instantiate(beartrap, beartrapSP.position, Quaternion.identity);
				}
			}
		}
		else if (PlayerPrefs.GetInt("MoreTraps", 0) == 1)
		{
			setsTrap = true;
			trapDropTimer = Random.Range(10, 25);
		}
		if (target != null)
		{
			agent.SetDestination(target.position);
			if (seeTimer > 0f && playerUnder)
			{
				HandleLookingUnder();
			}
		}
		else
		{
			NewNav();
		}
		if (lookUnderTimer > 2f)
		{
			lookUnderTimer = 0f;
			PlayerController.Instance.playerDead = true;
			PlayerInventory.Instance.spaceToDrop.SetActive(false);
			PlayerController.Instance.playerCamera.GetComponent<Camera>().fieldOfView = PlayerController.Instance.cameraMaxFOV;
			DaysController.Instance.staminaUI.SetActive(false);
			DaysController.Instance.nightVisScreen.gameObject.SetActive(false);
			playerHead.rotation = Quaternion.LookRotation(transform.position - playerHead.position, Vector3.up);
			Vector3 toPlayer = player.transform.position - anim.transform.position;
			anim.transform.rotation = Quaternion.LookRotation(new Vector3(toPlayer.x, 0f, toPlayer.z), Vector3.up);
			anim.CrossFade(lookBedAnim.name);
			SoundEffects.Instance.PlaySound(lookBedSound);
			EnemyAI[] enemies = Object.FindObjectsByType<EnemyAI>(FindObjectsSortMode.None);
			for (int i = 0; i < enemies.Length; i++)
			{
				enemies[i].playerUnder = false;
				enemies[i].playerLastSeenPos = Vector3.zero;
			}
			StartCoroutine(PlayerController.Instance.PlayerCaughtUnder());
		}
		if (noiseTimer > 0f)
		{
			noiseTimer -= Time.deltaTime;
		}
		else
		{
			noiseAgression = 0f;
			noiseTimer = 0f;
		}
		if (noiseAgression > noiseAggressionCap * 0.5f)
		{
			targetEyeColor = new Color(1f, 0f, 0f, 1f);
			targetPPColor = new Color(1f, 0.5f, 0.5f, 1f);
			targetHeartbeatVolume = 1f;
			targetHeartbeatPitch = 1f;
		}
		else
		{
			targetEyeColor = new Color(1f, 1f, 1f, 1f);
			targetPPColor = new Color(1f, 1f, 1f, 1f);
			targetHeartbeatVolume = 0f;
			targetHeartbeatPitch = 0.5f;
		}
		if (heartbeatLoop != null)
		{
			heartbeatLoop.volume = Mathf.Lerp(heartbeatLoop.volume, targetHeartbeatVolume, Time.deltaTime * 3f);
			heartbeatLoop.pitch = Mathf.Lerp(heartbeatLoop.pitch, targetHeartbeatPitch, Time.deltaTime * 3f);
		}
		if (pp != null && pp.profile != null && pp.profile.TryGetSettings<ColorGrading>(out var colorGrading))
		{
			colorGrading.colorFilter.value = Color.Lerp(colorGrading.colorFilter.value, targetPPColor, Time.deltaTime * colorLerpSpeed);
		}
		if (noiseAgression > noiseAggressionCap * 0.25f && noiseAgression <= noiseAggressionCap * 0.5f)
		{
			heartbeatLoop.volume = 1f;
			heartbeatLoop.pitch = 0.8f;
		}
		// Original quirk: this range is empty, so it never runs.
		if (noiseAgression > noiseAggressionCap / 3f && noiseAgression <= noiseAggressionCap / 3f)
		{
			heartbeatLoop.volume = 1f;
			heartbeatLoop.pitch = 1.3f;
		}
		if (noiseAgression >= noiseAggressionCap)
		{
			noiseTimer = 20f;
			heartbeatLoop.volume = 1f;
			heartbeatLoop.pitch = 1.5f;
			UIInfoText.Instance.ShowMessage(tooFast ? "SLOW DOWN!!! It's over..." : "TOO MUCH NOISE!!!", 1f);
			if (!playerUnder)
			{
				target = player.transform;
			}
			seeTimer = 100f;
			searchTimer = 0f;
			hearsObject = false;
			if (pp.profile.TryGetSettings<ColorGrading>(out var grading))
			{
				grading.colorFilter.value = new Color(1f, 0f, 0f, 1f);
			}
		}
	}

	public void HandlePatrol()
	{
		if (target == null)
		{
			NewNav();
		}
		else if (Vector3.Distance(transform.position, target.position) < 3f)
		{
			if (idleTimer < 3f)
			{
				idleTimer += Time.deltaTime;
				return;
			}
			idleTimer = 0f;
			NewNav();
		}
	}

	public void HandleChase()
	{
		target = player.transform;
		chaseMusic.volume += Time.deltaTime * 0.5f;
		ambience.volume -= Time.deltaTime * 0.5f;
		player.GetComponent<PlayerController>().stress = 100f;
		if (stareMode)
		{
			if (!seePlayer)
			{
				return;
			}
			mouth.enabled = false;
			stareTimer += Time.deltaTime;
			Vector3 toEnemy = enemyHeadPos.transform.position - playerHead.position;
			playerHead.rotation = Quaternion.LookRotation(toEnemy, Vector3.up);
			// Original quirk: the x component of the direction is stored as the camera pitch.
			player.GetComponent<PlayerController>().xRotation = toEnemy.x;
			Vector3 toPlayer = player.transform.position - anim.transform.position;
			player.transform.rotation = Quaternion.LookRotation(new Vector3(0f - toPlayer.x, -0f, 0f - toPlayer.z), Vector3.up);
			anim.transform.rotation = Quaternion.LookRotation(new Vector3(toPlayer.x, 0f, toPlayer.z), Vector3.up);
			if (stareTimer > 10f)
			{
				stareTimer = 0f;
				stareMode = false;
				startStareTimer = Random.Range(30, 90);
			}
			if (stareTimer < 2f)
			{
				return;
			}
			PlayerController controller = player.GetComponent<PlayerController>();
			if ((stareTimer > 2f && controller.moveInput.x != 0f) || player.GetComponent<PlayerController>().moveInput.z != 0f)
			{
				stareFuckTime = true;
			}
		}
		if (!seePlayer || playerUnder || ExitDoor.Instance.playerEscaping || playerUnder)
		{
			return;
		}
		if (player.GetComponent<PlayerController>().takingFallDamage)
		{
			agent.stoppingDistance = 1.5f;
			return;
		}
		agent.stoppingDistance = 0.3f;
		if (Vector3.Distance(transform.position, player.transform.position) < attackDistance)
		{
			CatchPlayer();
		}
	}

	private void CatchPlayer()
	{
		anim.CrossFade(attackAnim.name);
		anim[attackAnim.name].speed = 2f;
		hitStrength = noiseTimer * 2f + 50f;
		PlayerController controller = player.GetComponent<PlayerController>();
		controller.playerDead = true;
		controller.isCrouching = false;
		controller.controller.height = controller.standingHeight;
		controller.controller.center = new Vector3(0f, controller.standingCenter, 0f);
		controller.headContainerAnim.localPosition = new Vector3(0f, controller.headContainerStandingHeight, 0f);
		playerHead.rotation = Quaternion.LookRotation(enemyHeadPos.transform.position - playerHead.position, Vector3.up);
		Vector3 toPlayer = player.transform.position - anim.transform.position;
		anim.transform.rotation = Quaternion.LookRotation(new Vector3(toPlayer.x, 0f, toPlayer.z), Vector3.up);
		boneController.enabled = false;
		StartCoroutine(player.GetComponent<PlayerController>().PlayerCaught(enemyHeadPos.forward, hitStrength));
	}

	public void HandleSearching()
	{
		float searchTime = smarter ? 0.5f : 3f;
		if (searchTimer > searchTime)
		{
			NoisePoint.ClearNoisePoints();
			lookUnderTimer = 0f;
			seeTimer = 0f;
			searchTimer = 0f;
			hearsObject = false;
			enemyVoiceLines.Talk();
			setsTrap = true;
			trapDropTimer = Random.Range(1, 20);
			NewNav();
		}
		else
		{
			searchingNoise = true;
			searchTimer += Time.deltaTime;
		}
	}

	public void HandleSpeed()
	{
		if (stareMode && seePlayer)
		{
			if (!stareFuckTime)
			{
				agent.speed = 0f;
				return;
			}
		}
		else if (!stareFuckTime)
		{
			if (seeDoor)
			{
				agent.speed = 0f;
				return;
			}
			if (!hearsObject)
			{
				if (seeTimer <= 0f && searchTimer > 0f)
				{
					agent.speed = 0f;
					return;
				}
				if (seeTimer <= 0f && !runConfusePlayer)
				{
					agent.speed = walkSpeed;
					anim[walkAnim.name].speed = walkAnimSpeed;
					anim[huntWalkAnim.name].speed = walkAnimSpeed;
					return;
				}
			}
			agent.speed = noiseAgression + chaseSpeed + lockSpeed;
			anim[walkAnim.name].speed = noiseAgression + chaseAnimSpeed + lockSpeed * 2f;
			anim[huntWalkAnim.name].speed = noiseAgression + chaseAnimSpeed + lockSpeed * 2f;
			return;
		}
		agent.speed = 20f;
		anim[walkAnim.name].speed = 9.2f;
		anim[huntWalkAnim.name].speed = 9.2f;
	}

	public void HandleAnimations()
	{
		if (player.GetComponent<PlayerController>().playerDead)
		{
			agent.speed = 0f;
			return;
		}
		AnimationClip clip;
		if (agent.velocity == Vector3.zero)
		{
			clip = (searchTimer > 0f) ? searchAnim : idleAnim;
		}
		else
		{
			clip = (seeTimer > 0f) ? huntWalkAnim : walkAnim;
		}
		anim.CrossFade(clip.name);
		if (!playerUnder)
		{
			// Original quirk: sets an all-zero quaternion.
			anim.transform.rotation = default(Quaternion);
		}
	}

	public void HandleDoors()
	{
		if (!Physics.Raycast(enemyHeadPos.position, enemyHeadPos.forward, out var hit, 2.5f))
		{
			seeDoor = false;
			return;
		}
		if (!hit.transform.TryGetComponent<Door>(out var door) || !door.isClosed)
		{
			seeDoor = false;
			return;
		}
		seeDoor = true;
		if (PlayerPrefs.GetInt("FastDoors", 0) == 1)
		{
			doorTimer = 1f;
		}
		if (doorTimer < 1f)
		{
			doorTimer += Time.deltaTime;
			return;
		}
		doorTimer = 0f;
		if (noiseAgression >= noiseAggressionCap - 1f && !(door.breakClip == null))
		{
			if (door.navObstacle != null)
			{
				door.navObstacle.carving = false;
				door.navObstacle.enabled = false;
			}
			door.canInteract = false;
			door.isClosed = false;
			door.doorAnim.Play(door.breakClip.name);
			door.audioSource.PlayOneShot(door.breakSound);
			Object.Destroy(door.GetComponent<BoxCollider>());
			Object.Destroy(door);
		}
		else
		{
			door.Open();
		}
	}

	public virtual void HandleHearing()
	{
	}

	public void HandleLookingUnder()
	{
		if (!playerUnder || seeTimer <= 0f)
		{
			return;
		}
		agent.SetDestination(playerLastSeenPos);
		if (Vector3.Distance(transform.position, agent.pathEndPosition) < 0.5f)
		{
			Vector3 toPlayer = player.transform.position - anim.transform.position;
			anim.transform.rotation = Quaternion.LookRotation(new Vector3(toPlayer.x, 0f, toPlayer.z), Vector3.up);
			seeTimer = chaseTimer;
			lookUnderTimer += Time.deltaTime * 20f;
		}
		else
		{
			// Original quirk: sets an all-zero quaternion.
			anim.transform.rotation = default(Quaternion);
		}
	}

	public void HandleHeadMotors()
	{
		// Original quirk: every path disables the head motor.
		if (seeTimer > 0f)
		{
			if (boneController.enabled || player.GetComponent<PlayerController>().playerDead)
			{
				return;
			}
		}
		else if (!boneController.enabled)
		{
			return;
		}
		boneController.enabled = false;
	}

	public void ResetState()
	{
		seePlayer = false;
		lastSeenPlayer = false;
		hearsObject = false;
		stareFuckTime = false;
		idleTimer = 0f;
		seeTimer = 0f;
		doorTimer = 0f;
		lookTableTimer = 0f;
		if (boneController != null)
		{
			boneController.enabled = false;
		}
		if (chaseMusic != null)
		{
			chaseMusic.volume = 0f;
			ambience.volume = 0.5f;
		}
		if (agent == null)
		{
			return;
		}
		if (agent.enabled)
		{
			if (agent.isOnNavMesh)
			{
				agent.ResetPath();
			}
			else
			{
				Vector3 position = transform.position;
				if (NavMesh.SamplePosition(position, out var navHit, 2f, -1))
				{
					position = navHit.position;
				}
				agent.Warp(position);
			}
		}
		agent.velocity = Vector3.zero;
		agent.speed = (walkSpeed > 0f) ? walkSpeed : 2.3f;
	}

	public void NewNav()
	{
		ResetState();
		if (navs == null || navs.Length == 0)
		{
			target = null;
			return;
		}
		if (smarter)
		{
			setsTrap = true;
			trapDropTimer = Random.Range(4, 15);
		}
		if (!searchingNoise || Random.Range(0, 2) != 1)
		{
			if (!paintingDone)
			{
				target = navs[Random.Range(0, navs.Length)];
			}
		}
		else if (!paintingDone)
		{
			searchingNoise = false;
			switch ((int)room)
			{
			case 1:
				target = basementHiding;
				break;
			case 2:
				target = redBedroomHiding;
				break;
			case 5:
				target = closetHiding;
				break;
			case 7:
				target = bathroomHiding;
				break;
			case 8:
				target = hallwayHiding;
				break;
			}
		}
		runConfusePlayer = false;
		if (target == paintingWaypoint && paintingDone)
		{
			paintingDone = false;
			paintingKey.SetActive(true);
			UIInfoText.Instance.ShowMessage("Granny has rewarded you with a key", 5f);
		}
		if (target != paintingWaypoint && paintingDone)
		{
			target = paintingWaypoint;
		}
	}

	public void Respawn()
	{
		respawnEnemy.Respawn(this);
	}

	public void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			CatchPlayer();
		}
	}
}

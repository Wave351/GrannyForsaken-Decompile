using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
	public LayerMask uncrouchLayerCheck;

	[Header("Movement")]
	public float walkSpeed = 6f;

	public float runSpeed = 9f;

	public float crouchSpeed = 3f;

	public float mouseSensitivity = 2f;

	public float gravity = -20f;

	public CharacterController controller;

	public Transform playerCamera;

	public Transform headContainer;

	public Animation crouchAnim;

	public AnimationClip crouchClip;

	public AnimationClip unCrouchClip;

	public float verticalVelocity;

	public float xRotation;

	public bool isCrouching;

	public float moveSpeed;

	public bool playerDead;

	public Transform playerRagdoll;

	public GameObject bloodScreenNY;

	public AudioClip playerCaughtSound;

	public AudioClip crouchSound;

	public AudioClip unCrouchSound;

	public AudioClip fallDamageSound;

	public AudioSource inAirLoop;

	public float fallTimer;

	public bool takingFallDamage;

	public float stamina;

	public Image staminaBar;

	public bool isRunning;

	public Vector3 moveInput;

	public bool stare;

	public float standingHeight;

	public float crouchHeight;

	public float standingCenter;

	public float crouchCenter;

	public float crouchAnimSpeed;

	public Transform headContainerAnim;

	public float headContainerStandingHeight;

	public float headContainerCrouchHeight;

	public bool noRun;

	public GameObject mobileStuff;

	public Joystick joystick;

	public GameObject flashlight;

	public float stress;

	public AudioSource breathingLoop;

	public AudioClip breathingSlow;

	public AudioClip breathingMedium;

	public AudioClip breathingFast;

	public bool cantFall;

	public bool stuckInTrap;

	public float cameraMinFOV;

	public float cameraMaxFOV;

	public float cameraFOVSpeed;

	public AudioSource cameraZoomAudio;

	public AudioSource cameraScreenshot;

	public AudioClip cameraTakeShot;

	public Transform evidience;

	public bool noZoom;

	public bool lostMode;

	public static PlayerController Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
	}

	private void OnEnable()
	{
		StartCoroutine(CantFall());
	}

	private IEnumerator CantFall()
	{
		cantFall = true;
		yield return new WaitForSeconds(0.6f);
		cantFall = false;
	}

	private void Start()
	{
		stamina = 100f;
		noRun = PlayerPrefs.GetInt("NoRun", 0) == 1;
		if (PlayerPrefs.GetInt("SlowMovement", 0) == 1)
		{
			walkSpeed = 5f;
		}
	}

	private void Update()
	{
		if (flashlight.GetComponent<Flashlight>().used)
		{
			flashlight.SetActive(true);
		}
		if (stress > 100f)
		{
			stress = 100f;
		}
		if (stress > 0f)
		{
			stress -= Time.deltaTime * 5f;
			if (stress <= 50f && stress > 0f && breathingLoop.clip != breathingMedium)
			{
				breathingLoop.clip = breathingMedium;
				breathingLoop.volume = 0.8f;
				breathingLoop.Play();
			}
			if (stress <= 100f && stress > 50f && breathingLoop.clip != breathingFast)
			{
				breathingLoop.clip = breathingFast;
				breathingLoop.volume = 1f;
				breathingLoop.Play();
			}
		}
		else if (breathingLoop.clip != breathingSlow)
		{
			stress = 0f;
			breathingLoop.clip = breathingSlow;
			breathingLoop.volume = 0.5f;
			breathingLoop.Play();
		}
		float scroll = Input.GetAxis("Mouse ScrollWheel");
		if (OptionsMenu.Instance.isPaused)
		{
			scroll = 0f;
		}
		if (noZoom)
		{
			scroll = 0f;
		}
		if (Mathf.Abs(scroll) > 0f && playerCamera != null)
		{
			Camera camera = playerCamera.GetComponent<Camera>();
			float previousFov = camera.fieldOfView;
			if (camera != null)
			{
				camera.fieldOfView -= scroll * cameraFOVSpeed;
				camera.fieldOfView = Mathf.Clamp(camera.fieldOfView, cameraMinFOV, cameraMaxFOV);
			}
			if (camera.fieldOfView != previousFov)
			{
				cameraZoomAudio.volume = 1f;
			}
		}
		else
		{
			cameraZoomAudio.volume -= Time.deltaTime;
		}
		if (Vector3.Distance(transform.position, evidience.position) < 5f && Input.GetMouseButtonDown(0) && !cameraScreenshot.isPlaying)
		{
			cameraScreenshot.clip = cameraTakeShot;
			cameraScreenshot.Play();
		}
		controller.height = isCrouching ? crouchHeight : standingHeight;
		controller.center = new Vector3(0f, isCrouching ? crouchCenter : standingCenter, 0f);
		headContainerAnim.localPosition = new Vector3(0f, isCrouching ? headContainerCrouchHeight : headContainerStandingHeight, 0f);
		if (OptionsMenu.Instance.isPaused)
		{
			return;
		}
		if (ExitDoor.Instance.playerEscaping)
		{
			DaysController.Instance.staminaUI.GetComponent<CanvasGroup>().alpha -= Time.deltaTime * 2f;
			return;
		}
		if (!playerDead && !takingFallDamage)
		{
			HandleRun();
			HandleMovement();
			HandleLook();
			if (Input.GetKeyDown(KeyCode.C))
			{
				Crouch();
			}
			mouseSensitivity = PlayerPrefs.GetFloat("Sens", 2f);
		}
		else
		{
			DaysController.Instance.staminaUI.GetComponent<CanvasGroup>().alpha -= Time.deltaTime * 2f;
			playerCamera.GetComponent<Animation>().Stop("HeadBobAnimation");
			playerCamera.GetComponent<Animation>().Stop("HeadBobAnimation2");
			playerCamera.GetComponent<Animation>().Stop("HeadBobAnimation3");
		}
	}

	private void HandleMovement()
	{
		if (stuckInTrap)
		{
			playerCamera.GetComponent<Animation>().Stop("HeadBobAnimation");
			playerCamera.GetComponent<Animation>().Stop("HeadBobAnimation2");
			playerCamera.GetComponent<Animation>().Stop("HeadBobAnimation3");
			return;
		}
		if (lostMode)
		{
			walkSpeed = 6f;
			crouchSpeed = 2f;
			crouchHeight = 1.8f;
			crouchCenter = 0.45f;
			headContainerCrouchHeight = 0.8f;
		}
		float horizontal = Input.GetAxisRaw("Horizontal");
		float vertical = Input.GetAxisRaw("Vertical");
		if (mobileStuff.activeSelf)
		{
			horizontal = joystick.Horizontal;
			vertical = joystick.Vertical;
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
		}
		moveInput = (transform.right * horizontal + transform.forward * vertical).normalized;
		if (controller.isGrounded)
		{
			inAirLoop.volume = 0f;
			if (fallTimer > 0.2f && fallTimer < 0.5f && !takingFallDamage)
			{
				fallTimer = 0f;
				StartCoroutine(TakesFallDamage(false));
			}
			if (fallTimer >= 0.5f && !takingFallDamage)
			{
				fallTimer = 0f;
				StartCoroutine(TakesFallDamage(true));
			}
			verticalVelocity = -10f;
			fallTimer = 0f;
		}
		else if (!cantFall)
		{
			fallTimer += Time.deltaTime;
		}
		if (fallTimer > 0.3f)
		{
			inAirLoop.volume = 1f;
		}
		verticalVelocity += gravity * Time.deltaTime;
		moveSpeed = isCrouching ? crouchSpeed : (isRunning ? runSpeed : walkSpeed);
		Vector3 velocity = moveInput * moveSpeed + Vector3.up * verticalVelocity;
		controller.Move(velocity * Time.deltaTime);
		if (velocity.x == 0f && velocity.z == 0f)
		{
			playerCamera.GetComponent<Animation>().Stop("HeadBobAnimation");
			playerCamera.GetComponent<Animation>().Stop("HeadBobAnimation2");
			playerCamera.GetComponent<Animation>().Stop("HeadBobAnimation3");
			playerCamera.GetComponent<Animation>().CrossFade("HeadBobIdle");
		}
		else
		{
			int currentDay = DaysController.Instance.currentDay;
			if (currentDay == 1)
			{
				playerCamera.GetComponent<Animation>().CrossFade("HeadBobAnimation");
			}
			if (PlayerPrefs.GetInt("Limping", 0) == 0)
			{
				if (currentDay == 2)
				{
					playerCamera.GetComponent<Animation>().CrossFade("HeadBobAnimation2");
				}
				else if (currentDay > 2)
				{
					playerCamera.GetComponent<Animation>().CrossFade("HeadBobAnimation3");
				}
			}
			else
			{
				playerCamera.GetComponent<Animation>().CrossFade("HeadBobAnimation");
			}
		}
		if (!isCrouching)
		{
			playerCamera.GetComponent<AudioSource>().volume = lostMode ? 0.2f : 1f;
			if (isRunning)
			{
				playerCamera.GetComponent<Animation>()["HeadBobAnimation"].speed = 1.6f;
				playerCamera.GetComponent<Animation>()["HeadBobAnimation2"].speed = 1.6f;
				playerCamera.GetComponent<Animation>()["HeadBobAnimation3"].speed = 1.6f;
			}
			else if (lostMode)
			{
				playerCamera.GetComponent<Animation>()["HeadBobAnimation"].speed = 1f;
				playerCamera.GetComponent<Animation>()["HeadBobAnimation2"].speed = 1f;
				playerCamera.GetComponent<Animation>()["HeadBobAnimation3"].speed = 1f;
			}
			else
			{
				playerCamera.GetComponent<Animation>()["HeadBobAnimation"].speed = 1.3f;
				playerCamera.GetComponent<Animation>()["HeadBobAnimation2"].speed = 1.3f;
				playerCamera.GetComponent<Animation>()["HeadBobAnimation3"].speed = 1.3f;
			}
		}
		else if (!lostMode)
		{
			playerCamera.GetComponent<Animation>()["HeadBobAnimation"].speed = 0.8f;
			playerCamera.GetComponent<Animation>()["HeadBobAnimation2"].speed = 0.8f;
			playerCamera.GetComponent<Animation>()["HeadBobAnimation3"].speed = 0.8f;
			playerCamera.GetComponent<AudioSource>().volume = 0.5f;
		}
		else
		{
			playerCamera.GetComponent<Animation>()["HeadBobAnimation"].speed = 0.5f;
			playerCamera.GetComponent<Animation>()["HeadBobAnimation2"].speed = 0.5f;
			playerCamera.GetComponent<Animation>()["HeadBobAnimation3"].speed = 0.5f;
			playerCamera.GetComponent<AudioSource>().volume = 0.1f;
		}
	}

	private void HandleLook()
	{
		if (playerCamera == null)
		{
			return;
		}
		float lookX;
		float lookY;
		if (Application.isMobilePlatform && mobileStuff != null && mobileStuff.activeSelf)
		{
			if (Input.touchCount < 1)
			{
				return;
			}
			int i = 0;
			Touch touch;
			while (true)
			{
				if (i >= Input.touchCount)
				{
					return;
				}
				touch = Input.GetTouch(i);
				if (touch.position.x >= (float)Screen.width * 0.5f)
				{
					break;
				}
				i++;
			}
			lookX = touch.deltaPosition.x * 0.1f * mouseSensitivity;
			lookY = touch.deltaPosition.y * 0.1f * mouseSensitivity;
		}
		else
		{
			lookX = Input.GetAxis("Mouse X") * mouseSensitivity;
			lookY = Input.GetAxis("Mouse Y") * mouseSensitivity;
		}
		transform.Rotate(Vector3.up * lookX);
		xRotation = Mathf.Clamp(xRotation - lookY, -90f, 90f);
		headContainer.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
	}

	public void HandleCrouch()
	{
		if (Input.GetKeyDown(KeyCode.C))
		{
			Crouch();
		}
	}

	public void HandleSens()
	{
		mouseSensitivity = PlayerPrefs.GetFloat("Sens", 2f);
	}

	public void HandleRun()
	{
		if (Input.GetKey(KeyCode.LeftShift) && stamina > 0f && !noRun && (moveInput.x != 0f || moveInput.z != 0f))
		{
			if (!isCrouching)
			{
				isRunning = true;
				if (stamina > 0f)
				{
					stamina -= Time.deltaTime * 10f;
				}
				if ((bool)GameObject.FindGameObjectWithTag("NoisePoint"))
				{
					GameObject.FindGameObjectWithTag("NoisePoint").transform.position = transform.position;
				}
				else
				{
					NoisePoint.CreateNoisePoint(transform.position);
				}
			}
			else
			{
				isRunning = false;
				if (stamina < 100f)
				{
					RegenerateStamina();
				}
			}
		}
		else
		{
			isRunning = false;
			if (stamina <= 100f && stamina != 100f)
			{
				RegenerateStamina();
			}
		}
		if (stamina > 99f)
		{
			DaysController.Instance.staminaUI.GetComponent<CanvasGroup>().alpha -= Time.deltaTime * 2f;
		}
		else
		{
			DaysController.Instance.staminaUI.GetComponent<CanvasGroup>().alpha += Time.deltaTime * 2f;
		}
		staminaBar.fillAmount = stamina / 100f;
	}

	private void RegenerateStamina()
	{
		if (lostMode)
		{
			stamina += Time.deltaTime * 4f;
		}
		else if (stress > 80f)
		{
			stamina += Time.deltaTime * 5f;
		}
		else
		{
			stamina += Time.deltaTime * 15f;
		}
	}

	public void Crouch()
	{
		if (!isCrouching)
		{
			isCrouching = true;
			crouchAnim.CrossFade(crouchClip.name);
			crouchAnim[crouchClip.name].speed = 1.5f;
			SoundEffects.Instance.audioSource.PlayOneShot(crouchSound);
		}
		else if (!Physics.Raycast(playerCamera.position, Vector3.up, 1f, uncrouchLayerCheck))
		{
			isCrouching = false;
			crouchAnim.CrossFade(unCrouchClip.name);
			crouchAnim[unCrouchClip.name].speed = 1.5f;
			SoundEffects.Instance.audioSource.PlayOneShot(unCrouchSound);
		}
	}

	public IEnumerator PlayerCaught(Vector3 forwardForce, float strength)
	{
		playerCamera.GetComponent<Camera>().fieldOfView = cameraMaxFOV;
		if (isCrouching)
		{
			isCrouching = false;
			crouchAnim.CrossFade(unCrouchClip.name);
			crouchAnim[unCrouchClip.name].speed = 1.5f;
		}
		AudioSource.PlayClipAtPoint(playerCaughtSound, transform.position);
		PlayerInventory.Instance.DropItems();
		PlayerInventory.Instance.spaceToDrop.SetActive(false);
		DaysController.Instance.staminaUI.SetActive(false);
		DaysController.Instance.trapUI.SetActive(false);
		DaysController.Instance.nightVisScreen.gameObject.SetActive(false);
		yield return new WaitForSeconds(0.35f);
		Transform ragdoll = Object.Instantiate(playerRagdoll, transform.position, transform.rotation);
		ragdoll.Find("Bone").GetComponent<Rigidbody>().AddForce(forwardForce * strength, ForceMode.Impulse);
		bloodScreenNY.SetActive(true);
		base.gameObject.SetActive(false);
		DaysController.Instance.StartCoroutine(DaysController.Instance.EndDay());
	}

	public IEnumerator PlayerCaughtUnder()
	{
		yield return new WaitForSeconds(0.3f);
		DaysController.Instance.StartCoroutine(DaysController.Instance.EndDayUnder());
	}

	public IEnumerator TakesFallDamage(bool die)
	{
		inAirLoop.volume = 0f;
		takingFallDamage = true;
		playerCamera.GetComponent<Animation>().Stop("HeadBobAnimation");
		playerCamera.GetComponent<Animation>().Stop("HeadBobAnimation2");
		playerCamera.GetComponent<Animation>().Stop("HeadBobAnimation3");
		NoisePoint.CreateNoisePoint(transform.position, true);
		if (isCrouching)
		{
			isCrouching = false;
			crouchAnim.CrossFade(unCrouchClip.name);
			crouchAnim[unCrouchClip.name].speed = 100f;
		}
		if (!die)
		{
			SoundEffects.Instance.audioSource.PlayOneShot(fallDamageSound);
			takingFallDamage = true;
			transform.Find("HeadContainer").GetComponent<Animation>().Play("playerLandBad");
			yield return new WaitForSeconds(3.6f);
		}
		else
		{
			AudioSource.PlayClipAtPoint(fallDamageSound, transform.position);
			PlayerInventory.Instance.DropItems();
			Transform ragdoll = Object.Instantiate(playerRagdoll, transform.position, transform.rotation);
			ragdoll.Find("Bone").GetComponent<Rigidbody>().AddForce(transform.forward * 10f, ForceMode.Impulse);
			bloodScreenNY.SetActive(true);
			base.gameObject.SetActive(false);
			DaysController.Instance.StartCoroutine(DaysController.Instance.EndDay());
		}
		takingFallDamage = false;
	}
}

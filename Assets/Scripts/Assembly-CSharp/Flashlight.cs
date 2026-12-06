using UnityEngine;

public class Flashlight : MonoBehaviour
{
	[Tooltip("Transform to follow (usually the player camera). If left empty, Camera.main will be used.")]
	public Transform target;

	public GameObject player;

	[Tooltip("Local position offset relative to the target (in target's local space).")]
	public Vector3 positionOffset = new Vector3(0.3f, -0.2f, 0.6f);

	[Tooltip("Local rotation offset relative to the target (Euler degrees).")]
	public Vector3 rotationOffsetEuler;

	[Tooltip("Time (seconds) used by SmoothDamp for position. Smaller = tighter follow.")]
	public float positionSmoothTime = 0.06f;

	[Tooltip("Rotation smoothing factor (0..1). Higher = snappier rotation.")]
	[Range(0.01f, 1f)]
	public float rotationSmoothness = 0.15f;

	[Tooltip("If true, immediately snap into place on Start instead of smoothing the first frame.")]
	public bool snapOnStart = true;

	private Vector3 _positionVelocity;

	private bool _didInitialSnap;

	public bool used;

	private void Start()
	{
		if (PlayerPrefs.GetInt("Darker", 0) == 0)
		{
			Object.Destroy(base.gameObject);
		}
		if (target == null && Camera.main != null)
		{
			target = Camera.main.transform;
		}
		if (snapOnStart)
		{
			SnapToTarget();
			_didInitialSnap = true;
		}
	}

	private void Update()
	{
		if (!player.activeSelf)
		{
			base.gameObject.SetActive(false);
		}
	}

	private void LateUpdate()
	{
		if (!(target == null))
		{
			Vector3 desiredPosition = target.TransformPoint(positionOffset);
			Quaternion desiredRotation = target.rotation * Quaternion.Euler(rotationOffsetEuler);
			transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref _positionVelocity, positionSmoothTime, float.PositiveInfinity, Time.deltaTime);
			float t = 1f - Mathf.Exp((0f - rotationSmoothness) * 60f * Time.deltaTime);
			transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, t);
		}
	}

	public void SnapToTarget()
	{
		if (target == null && Camera.main != null)
		{
			target = Camera.main.transform;
		}
		if (!(target == null))
		{
			transform.position = target.TransformPoint(positionOffset);
			transform.rotation = target.rotation * Quaternion.Euler(rotationOffsetEuler);
			_positionVelocity = Vector3.zero;
		}
	}

	private void OnEnable()
	{
		GetComponent<AudioSource>().Play();
	}
}

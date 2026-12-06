using UnityEngine;
using UnityEngine.SceneManagement;

public class CheckLayers : MonoBehaviour
{
	[Tooltip("If true, will automatically log all objects in the configured layer on Start.")]
	[SerializeField]
	private bool logOnStart;

	private const int TargetLayer = 12;

	private void Start()
	{
		if (logOnStart)
		{
			LogAllInLayer();
		}
	}

	[ContextMenu("Log Objects In Layer")]
	public void LogAllInLayer()
	{
		GameObject[] roots = SceneManager.GetActiveScene().GetRootGameObjects();
		int count = 0;
		for (int i = 0; i < roots.Length; i++)
		{
			Transform[] all = roots[i].GetComponentsInChildren<Transform>(true);
			for (int j = 0; j < all.Length; j++)
			{
				Transform t = all[j];
				GameObject go = t.gameObject;
				if (go.layer == TargetLayer)
				{
					Debug.Log(string.Format("Found [Layer {0}] -> {1}", go.layer, GetTransformPath(t)), go);
					count++;
				}
			}
		}
		Debug.Log(string.Format("LogAllInLayer: Found {0} object(s) in layer index {1}.", count, TargetLayer));
	}

	private static string GetTransformPath(Transform t)
	{
		if (t == null)
		{
			return string.Empty;
		}
		string path = t.name;
		while ((t = t.parent) != null)
		{
			path = t.name + "/" + path;
		}
		return path;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.layer == TargetLayer)
		{
			Debug.Log(string.Format("{0} is in layer index {1} (trigger enter).", other.gameObject.name, TargetLayer), other.gameObject);
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (collision.gameObject.layer == TargetLayer)
		{
			Debug.Log(string.Format("{0} is in layer index {1} (collision enter).", collision.gameObject.name, TargetLayer), collision.gameObject);
		}
	}
}

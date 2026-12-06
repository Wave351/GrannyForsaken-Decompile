using UnityEngine;

public class PreSpawnItem : MonoBehaviour
{
	public bool canSpawnInDrawers;

	public bool canSpawnInCabinets;

	public bool canSpawnOnTables;

	public void Spawn()
	{
		Random.Range(0, 3);
		if (canSpawnInDrawers)
		{
			SpawnInDrawer();
		}
	}

	public void SpawnInDrawer()
	{
		Drawer[] drawers = Object.FindObjectsByType<Drawer>(FindObjectsSortMode.None);
		int index = Random.Range(0, drawers.Length);
		transform.SetParent(drawers[index].transform);
		transform.localPosition = drawers[index].transform.localPosition;
		transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, transform.localPosition.z + 0.2f);
		// The original builds a Quaternion with a raw z component in degrees; kept as-is.
		transform.localRotation = new Quaternion(transform.localRotation.x, transform.localRotation.y, Random.Range(0, 360), transform.localRotation.w);
		transform.localScale = transform.localScale * 1.5f;
	}

	public void SpawnInCabinet()
	{
	}

	public void SpawnOnTable()
	{
	}
}

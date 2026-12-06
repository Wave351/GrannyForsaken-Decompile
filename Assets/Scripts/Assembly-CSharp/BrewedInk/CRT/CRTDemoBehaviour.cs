using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BrewedInk.CRT
{
	public class CRTDemoBehaviour : MonoBehaviour
	{
		[Header("Scene References")]
		public CRTCameraBehaviour crtCamera;

		public List<Transform> spin;

		[Header("Asset References")]
		public CRTDataObject[] demoValues;

		[Header("Runtime data")]
		public int currentDemoIndex;

		[ContextMenu("Next Demo")]
		public void GotoNextDemo()
		{
			CRTDataObject start = demoValues[currentDemoIndex];
			currentDemoIndex = (currentDemoIndex + 1) % demoValues.Length;
			CRTDataObject end = demoValues[currentDemoIndex];
			float duration = 1f;
			StartCoroutine(Animation());
			IEnumerator Animation()
			{
				crtCamera.data = start.data;
				float endTime = Time.realtimeSinceStartup + duration;
				while (Time.realtimeSinceStartup < endTime)
				{
					crtCamera.data = CRTData.Lerp(start.data, end.data, 1f - (endTime - Time.realtimeSinceStartup) / duration);
					yield return null;
				}
				crtCamera.data = end.data;
			}
		}

		[ContextMenu("Zoom in!")]
		public void ZoomIn()
		{
			float startZoom = 2f;
			float duration = 2f;
			float endZoom = 1.1f;
			StartCoroutine(Animation());
			IEnumerator Animation()
			{
				crtCamera.data.zoom = startZoom;
				float endTime = Time.realtimeSinceStartup + duration;
				while (Time.realtimeSinceStartup < endTime)
				{
					float t = 1f - (endTime - Time.realtimeSinceStartup) / duration;
					crtCamera.data.zoom = Mathf.Lerp(startZoom, endZoom, t);
					yield return null;
				}
				crtCamera.data.zoom = endZoom;
			}
		}

		private void Start()
		{
			if (crtCamera == null)
			{
				Debug.LogWarning("The crtCamera field hasn't been assigned! Null references will likely abound in short order... :(");
			}
			ZoomIn();
		}

		private void Update()
		{
			if (Input.GetKeyDown(KeyCode.Space))
			{
				GotoNextDemo();
			}
			foreach (Transform item in spin)
			{
				item.Rotate(Time.deltaTime * 10f, 0f, 0f);
			}
		}
	}
}

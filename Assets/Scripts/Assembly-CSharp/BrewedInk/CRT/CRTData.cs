using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace BrewedInk.CRT
{
	[Serializable]
	public class CRTData
	{
		[Tooltip("A value of 0 means no down-sampling. Any number above 1 will down-sample the texture by the value.")]
		public int pixelationAmount;

		[Tooltip("Each channel controls the maximum amount of values for that channel. A value of 0 means infinite values.")]
		public ColorChannels maxColorChannels;

		[Tooltip("0 means no dithering. 1 means all dithering. Dithering will help shade a color crunched image to look like it has more coloring that it really does. This dithering uses a 4x4 bayer dithering matrix.")]
		[Range(0f, 1f)]
		[FormerlySerializedAs("dithering")]
		public float dithering4;

		[Tooltip("0 means no dithering. 1 means all dithering. Dithering will help shade a color crunched image to look like it has more coloring that it really does. This dithering uses a 8x8 bayer dithering matrix.")]
		[Range(0f, 1f)]
		public float dithering8;

		[Tooltip("Controls the dark vignette around the inside of the screen")]
		[Range(0f, 1f)]
		public float vignette = 0.1f;

		[Tooltip("Controls how visible the inner picture is.")]
		[Range(0f, 20f)]
		public float innerCurve = 20f;

		[Tooltip("Controls how curved the monitor is")]
		[Range(0f, 0.5f)]
		public float monitorCurve = 0.1f;

		[Tooltip("Controls how big the inner monitor is")]
		[HideInInspector]
		public ScreenDimensions monitorInnerSize;

		[Tooltip("Controls how big the inner monitor is")]
		public ScreenDimensions monitorOutterSize = new ScreenDimensions
		{
			width = 0.1f,
			height = 0.1f
		};

		[Tooltip("Controls how zoomed in the camera is")]
		[Range(0f, 2f)]
		public float zoom = 1f;

		[Tooltip("Controls how round the edge of the screen is")]
		[Range(0f, 1f)]
		[HideInInspector]
		public float monitorRoundness = 0.2f;

		[Tooltip("A detail texture for the monitor")]
		public Texture2D monitorTexture;

		[Tooltip("A tint color for the monitor")]
		public Color monitorColor = Color.grey;

		[Tooltip("The higher the value, the darker the inner monitor section")]
		[Range(0f, 1f)]
		public float innerMonitorDarkness = 0.6f;

		[Tooltip("The higher the value, the shinier the inner monitor section")]
		[Range(0f, 1f)]
		public float innerMonitorShine = 0.1f;

		[Tooltip("Controls the horizontal scan color lines")]
		public ColorScan colorScans = new ColorScan
		{
			greenChannelMultiplier = 0.1f,
			redBlueChannelMultiplier = 0.15f,
			sizeMultiplier = 2f
		};

		[Range(-0.1f, 0.1f)]
		[HideInInspector]
		public float innerMonitorShineRadius = -0.087f;

		[Range(0.1f, 10f)]
		[HideInInspector]
		public float innerMonitorShineCurve = 10f;

		public CRTData Clone()
		{
			return JsonUtility.FromJson<CRTData>(JsonUtility.ToJson(this));
		}

		public static CRTData Lerp(CRTData a, CRTData b, float t)
		{
			CRTData c = JsonUtility.FromJson<CRTData>(JsonUtility.ToJson(b));
			c.zoom = Mathf.Lerp(a.zoom, b.zoom, t);
			c.dithering4 = Mathf.Lerp(a.dithering4, b.dithering4, t);
			c.dithering8 = Mathf.Lerp(a.dithering8, b.dithering8, t);
			c.vignette = Mathf.Lerp(a.vignette, b.vignette, t);
			c.innerCurve = Mathf.Lerp(a.innerCurve, b.innerCurve, t);
			c.monitorCurve = Mathf.Lerp(a.monitorCurve, b.monitorCurve, t);
			c.monitorRoundness = Mathf.Lerp(a.monitorRoundness, b.monitorRoundness, t);
			c.innerMonitorDarkness = Mathf.Lerp(a.innerMonitorDarkness, b.innerMonitorDarkness, t);
			c.innerMonitorShine = Mathf.Lerp(a.innerMonitorShine, b.innerMonitorShine, t);
			c.innerMonitorShineCurve = Mathf.Lerp(a.innerMonitorShineCurve, b.innerMonitorShineCurve, t);
			c.innerMonitorShineRadius = Mathf.Lerp(a.innerMonitorShineRadius, b.innerMonitorShineRadius, t);
			c.colorScans.sizeMultiplier = Mathf.Lerp(a.colorScans.sizeMultiplier, b.colorScans.sizeMultiplier, t);
			c.colorScans.greenChannelMultiplier = Mathf.Lerp(a.colorScans.greenChannelMultiplier, b.colorScans.greenChannelMultiplier, t);
			c.colorScans.redBlueChannelMultiplier = Mathf.Lerp(a.colorScans.redBlueChannelMultiplier, b.colorScans.redBlueChannelMultiplier, t);
			c.monitorColor = Color.Lerp(a.monitorColor, b.monitorColor, t);
			c.maxColorChannels.greyScale = Mathf.Lerp(a.maxColorChannels.greyScale, b.maxColorChannels.greyScale, t);
			c.maxColorChannels.blue = (int)Mathf.Lerp(a.maxColorChannels.blue, b.maxColorChannels.blue, t);
			c.maxColorChannels.green = (int)Mathf.Lerp(a.maxColorChannels.green, b.maxColorChannels.green, t);
			c.maxColorChannels.red = (int)Mathf.Lerp(a.maxColorChannels.red, b.maxColorChannels.red, t);
			c.pixelationAmount = (int)Mathf.Lerp(a.pixelationAmount, b.pixelationAmount, t);
			c.monitorInnerSize.height = Mathf.Lerp(a.monitorInnerSize.height, b.monitorInnerSize.height, t);
			c.monitorInnerSize.width = Mathf.Lerp(a.monitorInnerSize.width, b.monitorInnerSize.width, t);
			c.monitorOutterSize.height = Mathf.Lerp(a.monitorOutterSize.height, b.monitorOutterSize.height, t);
			c.monitorOutterSize.width = Mathf.Lerp(a.monitorOutterSize.width, b.monitorOutterSize.width, t);
			return c;
		}
	}
}

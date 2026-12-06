using System.Collections.Generic;
using TMPro;
using PSXShaderKit;
using UnityEngine;
using UnityEngine.UI;

public class OptionsController : MonoBehaviour
{
	public Slider diffSlider;

	public Slider volumeSlider;

	public TextMeshProUGUI diffText;

	public Slider presetSlider;

	public TextMeshProUGUI presetText;

	public TextMeshProUGUI diffInfoText;

	public Toggle musicToggle;

	public Toggle darkerToggle;

	public Toggle extraLocksToggle;

	public Toggle creaksToggle;

	public Toggle smarterToggle;

	public Toggle noRunToggle;

	public Toggle blockAreasToggle;

	public Toggle loudDoorsToggle;

	public Toggle oneDayToggle;

	public Toggle fasterDoorsToggle;

	public Toggle slowMovementToggle;

	public Toggle hearMoreToggle;

	public Toggle psxToggle;

	public Toggle limpingToggle;

	public Toggle moreTrapsToggle;

	public Toggle stalkerToggle;

	public Toggle paranoiaToggle;

	public Toggle vanillaToggle;

	public Toggle lostToggle;

	public AudioSource music;

	public AudioClip menuClick;

	public TMP_Dropdown resolutionDropdown;

	private List<Resolution> availableResolutions = new List<Resolution>();

	public TMP_Dropdown qualityDropdown;

	public void Start()
	{
		diffSlider.value = PlayerPrefs.GetInt("Diff", 1);
		volumeSlider.value = PlayerPrefs.GetFloat("Volume", 1f);
		presetSlider.value = PlayerPrefs.GetInt("PresetSlider");
		AudioListener.volume = PlayerPrefs.GetFloat("Volume", 1f);
		if (PlayerPrefs.GetInt("Music", 1) == 1)
		{
			musicToggle.isOn = true;
			music.Play();
		}
		else if (PlayerPrefs.GetInt("Music", 1) == 0)
		{
			musicToggle.isOn = false;
			music.Stop();
		}
		if (PlayerPrefs.GetInt("Darker", 0) == 1)
		{
			darkerToggle.isOn = true;
			RenderSettings.fog = true;
		}
		else if (PlayerPrefs.GetInt("Darker", 0) == 0)
		{
			darkerToggle.isOn = false;
			RenderSettings.fog = false;
		}
		if (PlayerPrefs.GetInt("ExtraLocks", 0) == 1)
		{
			extraLocksToggle.isOn = true;
		}
		else if (PlayerPrefs.GetInt("ExtraLocks", 0) == 0)
		{
			extraLocksToggle.isOn = false;
		}
		if (PlayerPrefs.GetInt("Creaks", 0) == 1)
		{
			creaksToggle.isOn = true;
		}
		else if (PlayerPrefs.GetInt("Creaks", 0) == 0)
		{
			creaksToggle.isOn = false;
		}
		if (PlayerPrefs.GetInt("Smarter", 0) == 1)
		{
			smarterToggle.isOn = true;
		}
		else if (PlayerPrefs.GetInt("Smarter", 0) == 0)
		{
			smarterToggle.isOn = false;
		}
		if (PlayerPrefs.GetInt("NoRun", 0) == 1)
		{
			noRunToggle.isOn = true;
		}
		else if (PlayerPrefs.GetInt("NoRun", 0) == 0)
		{
			noRunToggle.isOn = false;
		}
		if (PlayerPrefs.GetInt("BlockAreas", 0) == 1)
		{
			blockAreasToggle.isOn = true;
		}
		else if (PlayerPrefs.GetInt("BlockAreas", 0) == 0)
		{
			blockAreasToggle.isOn = false;
		}
		if (PlayerPrefs.GetInt("LoudDoors", 0) == 1)
		{
			loudDoorsToggle.isOn = true;
		}
		else if (PlayerPrefs.GetInt("LoudDoors", 0) == 0)
		{
			loudDoorsToggle.isOn = false;
		}
		if (PlayerPrefs.GetInt("OneDay", 0) == 1)
		{
			oneDayToggle.isOn = true;
		}
		else if (PlayerPrefs.GetInt("OneDay", 0) == 0)
		{
			oneDayToggle.isOn = false;
		}
		if (PlayerPrefs.GetInt("FastDoors", 0) == 1)
		{
			fasterDoorsToggle.isOn = true;
		}
		else if (PlayerPrefs.GetInt("FastDoors", 0) == 0)
		{
			fasterDoorsToggle.isOn = false;
		}
		if (PlayerPrefs.GetInt("SlowMovement", 0) == 1)
		{
			slowMovementToggle.isOn = true;
		}
		else if (PlayerPrefs.GetInt("SlowMovement", 0) == 0)
		{
			slowMovementToggle.isOn = false;
		}
		if (PlayerPrefs.GetInt("HearMore", 0) == 1)
		{
			hearMoreToggle.isOn = true;
		}
		else if (PlayerPrefs.GetInt("HearMore", 0) == 0)
		{
			hearMoreToggle.isOn = false;
		}
		if (PlayerPrefs.GetInt("PSXMode", 0) == 1)
		{
			psxToggle.isOn = true;
		}
		else if (PlayerPrefs.GetInt("PSXMode", 0) == 0)
		{
			psxToggle.isOn = false;
		}
		if (PlayerPrefs.GetInt("Limping", 0) == 0)
		{
			limpingToggle.isOn = true;
		}
		else if (PlayerPrefs.GetInt("Limping", 0) == 1)
		{
			limpingToggle.isOn = false;
		}
		if (PlayerPrefs.GetInt("MoreTraps", 0) == 0)
		{
			moreTrapsToggle.isOn = false;
		}
		else if (PlayerPrefs.GetInt("MoreTraps", 0) == 1)
		{
			moreTrapsToggle.isOn = true;
		}
		if (PlayerPrefs.GetInt("Stalker", 0) == 0)
		{
			stalkerToggle.isOn = false;
		}
		else if (PlayerPrefs.GetInt("Stalker", 0) == 1)
		{
			stalkerToggle.isOn = true;
		}
		if (PlayerPrefs.GetInt("Paranoia", 0) == 0)
		{
			paranoiaToggle.isOn = false;
		}
		else if (PlayerPrefs.GetInt("Paranoia", 0) == 1)
		{
			paranoiaToggle.isOn = true;
		}
		if (PlayerPrefs.GetInt("Vanilla", 0) == 0)
		{
			vanillaToggle.isOn = false;
		}
		else if (PlayerPrefs.GetInt("Vanilla", 0) == 1)
		{
			vanillaToggle.isOn = true;
		}
		if (PlayerPrefs.GetInt("Lost", 0) == 0)
		{
			lostToggle.isOn = false;
		}
		else if (PlayerPrefs.GetInt("Lost", 0) == 1)
		{
			lostToggle.isOn = true;
		}
		if (resolutionDropdown != null)
		{
			Resolution[] resolutions = Screen.resolutions;
			resolutionDropdown.ClearOptions();
			List<string> options = new List<string>();
			availableResolutions.Clear();
			Dictionary<string, Resolution> unique = new Dictionary<string, Resolution>();
			for (int i = 0; i < resolutions.Length; i++)
			{
				Resolution resolution = resolutions[i];
				// Only 4:3 resolutions are offered, keeping the highest refresh rate of each size.
				if (resolution.height != 0 && resolution.width * 3 == resolution.height * 4)
				{
					string key = resolution.width + "x" + resolution.height;
					Resolution existing;
					if (!unique.TryGetValue(key, out existing) || resolution.refreshRate > existing.refreshRate)
					{
						unique[key] = resolution;
					}
				}
			}
			List<Resolution> sorted = new List<Resolution>(unique.Values);
			sorted.Sort((Resolution a, Resolution b) => (a.width.CompareTo(b.width) == 0) ? a.height.CompareTo(b.height) : a.width.CompareTo(b.width));
			int currentIndex = 0;
			for (int j = 0; j < sorted.Count; j++)
			{
				Resolution resolution2 = sorted[j];
				availableResolutions.Add(resolution2);
				options.Add(resolution2.width + " x " + resolution2.height);
				if (resolution2.width == Screen.currentResolution.width && resolution2.height == Screen.currentResolution.height)
				{
					currentIndex = j;
				}
			}
			resolutionDropdown.AddOptions(options);
			int saved = PlayerPrefs.HasKey("Resolution") ? PlayerPrefs.GetInt("Resolution", currentIndex) : Mathf.Max(0, availableResolutions.Count - 1);
			resolutionDropdown.value = Mathf.Clamp(saved, 0, Mathf.Max(0, availableResolutions.Count - 1));
			resolutionDropdown.RefreshShownValue();
			if (availableResolutions.Count > 0)
			{
				ChangeResolution(resolutionDropdown.value);
			}
		}
		if (qualityDropdown != null)
		{
			List<string> qualities = new List<string> { "Low", "Medium", "High" };
			qualityDropdown.ClearOptions();
			qualityDropdown.AddOptions(qualities);
			qualityDropdown.value = Mathf.Clamp(PlayerPrefs.GetInt("Quality", 2), 0, qualities.Count - 1);
			qualityDropdown.RefreshShownValue();
			ChangeQuality(qualityDropdown.value);
		}
	}

	public void ChangeDiff(float val)
	{
		diffSlider.value = val;
		PlayerPrefs.SetInt("Diff", (int)val);
		SoundEffects.Instance.audioSource.PlayOneShot(menuClick);
		if (val == 0f)
		{
			diffText.text = "Difficulty - Easy";
			diffInfoText.text = "Difficulty - Easy\r\n- Granny moves slower\r\n- Granny is calmer to noise\r\n- You might survive";
		}
		else if (val == 1f)
		{
			diffText.text = "Difficulty - Normal";
			diffInfoText.text = "Difficulty - Normal\r\n- You probably won't survive";
		}
		else if (val == 2f)
		{
			diffText.text = "Difficulty - Hard";
			diffInfoText.text = "Difficulty - Hard\r\n- Granny moves faster and gets angry faster\r\n- You likely won't survive";
		}
		else if (val == 3f)
		{
			diffText.text = "Difficulty - Extreme";
			diffInfoText.text = "Difficulty - Extreme\r\n- Granny moves faster than you\r\n- You won't survive";
		}
		else if (val == 4f)
		{
			diffText.text = "Difficulty - Forsaken";
			diffInfoText.text = "Difficulty - Forsaken\r\n- Granny moves much faster than you\r\n- You DON'T stand a chance";
		}
		if (diffSlider.value > 2f)
		{
			SoundEffects.Instance.audioSource.PlayOneShot(menuClick);
			darkerToggle.isOn = true;
			PlayerPrefs.SetInt("Darker", 1);
			RenderSettings.fog = true;
			darkerToggle.interactable = false;
			SoundEffects.Instance.audioSource.PlayOneShot(menuClick);
			extraLocksToggle.isOn = true;
			PlayerPrefs.SetInt("ExtraLocks", 1);
			extraLocksToggle.interactable = false;
			SoundEffects.Instance.audioSource.PlayOneShot(menuClick);
			creaksToggle.isOn = true;
			PlayerPrefs.SetInt("Creaks", 1);
			creaksToggle.interactable = false;
		}
		else
		{
			darkerToggle.interactable = true;
			extraLocksToggle.interactable = true;
			creaksToggle.interactable = true;
		}
	}

	public void MusicToggle(bool val)
	{
		SoundEffects.Instance.audioSource.PlayOneShot(menuClick);
		musicToggle.isOn = val;
		if (!val)
		{
			PlayerPrefs.SetInt("Music", 0);
			music.Stop();
		}
		else
		{
			PlayerPrefs.SetInt("Music", 1);
			music.Play();
		}
	}

	public void DarkerToggle(bool val)
	{
		SoundEffects.Instance.audioSource.PlayOneShot(menuClick);
		darkerToggle.isOn = val;
		if (!val)
		{
			PlayerPrefs.SetInt("Darker", 0);
			RenderSettings.fog = false;
		}
		else
		{
			PlayerPrefs.SetInt("Darker", 1);
			RenderSettings.fog = true;
		}
	}

	public void ExtraLocksToggle(bool val)
	{
		SoundEffects.Instance.audioSource.PlayOneShot(menuClick);
		extraLocksToggle.isOn = val;
		if (!val)
		{
			PlayerPrefs.SetInt("ExtraLocks", 0);
		}
		else
		{
			PlayerPrefs.SetInt("ExtraLocks", 1);
		}
	}

	public void CreaksToggle(bool val)
	{
		SoundEffects.Instance.audioSource.PlayOneShot(menuClick);
		creaksToggle.isOn = val;
		if (!val)
		{
			PlayerPrefs.SetInt("Creaks", 0);
		}
		else
		{
			PlayerPrefs.SetInt("Creaks", 1);
		}
	}

	public void SmarterToggle(bool val)
	{
		SoundEffects.Instance.audioSource.PlayOneShot(menuClick);
		smarterToggle.isOn = val;
		if (!val)
		{
			PlayerPrefs.SetInt("Smarter", 0);
		}
		else
		{
			PlayerPrefs.SetInt("Smarter", 1);
		}
	}

	public void NoRunToggle(bool val)
	{
		SoundEffects.Instance.audioSource.PlayOneShot(menuClick);
		noRunToggle.isOn = val;
		if (!val)
		{
			PlayerPrefs.SetInt("NoRun", 0);
		}
		else
		{
			PlayerPrefs.SetInt("NoRun", 1);
		}
	}

	public void BlockAreasToggle(bool val)
	{
		SoundEffects.Instance.audioSource.PlayOneShot(menuClick);
		blockAreasToggle.isOn = val;
		if (!val)
		{
			PlayerPrefs.SetInt("BlockAreas", 0);
		}
		else
		{
			PlayerPrefs.SetInt("BlockAreas", 1);
		}
	}

	public void LoudDoorsToggle(bool val)
	{
		SoundEffects.Instance.audioSource.PlayOneShot(menuClick);
		loudDoorsToggle.isOn = val;
		if (!val)
		{
			PlayerPrefs.SetInt("LoudDoors", 0);
		}
		else
		{
			PlayerPrefs.SetInt("LoudDoors", 1);
		}
	}

	public void OneDayToggle(bool val)
	{
		SoundEffects.Instance.audioSource.PlayOneShot(menuClick);
		oneDayToggle.isOn = val;
		if (!val)
		{
			PlayerPrefs.SetInt("OneDay", 0);
		}
		else
		{
			PlayerPrefs.SetInt("OneDay", 1);
		}
	}

	public void FasterDoorsToggle(bool val)
	{
		SoundEffects.Instance.audioSource.PlayOneShot(menuClick);
		fasterDoorsToggle.isOn = val;
		if (!val)
		{
			PlayerPrefs.SetInt("FastDoors", 0);
		}
		else
		{
			PlayerPrefs.SetInt("FastDoors", 1);
		}
	}

	public void SlowMovementToggle(bool val)
	{
		SoundEffects.Instance.audioSource.PlayOneShot(menuClick);
		slowMovementToggle.isOn = val;
		if (!val)
		{
			PlayerPrefs.SetInt("SlowMovement", 0);
		}
		else
		{
			PlayerPrefs.SetInt("SlowMovement", 1);
		}
	}

	public void HearMoreToggle(bool val)
	{
		SoundEffects.Instance.audioSource.PlayOneShot(menuClick);
		hearMoreToggle.isOn = val;
		if (!val)
		{
			PlayerPrefs.SetInt("HearMore", 0);
		}
		else
		{
			PlayerPrefs.SetInt("HearMore", 1);
		}
	}

	public void PSXToggle(bool val)
	{
		SoundEffects.Instance.audioSource.PlayOneShot(menuClick);
		psxToggle.isOn = val;
		if (!val)
		{
			PlayerPrefs.SetInt("PSXMode", 0);
			PSXShaderManager[] managers = Object.FindObjectsByType<PSXShaderManager>(FindObjectsSortMode.None);
			for (int i = 0; i < managers.Length; i++)
			{
				managers[i].enabled = false;
				managers[i].GetComponent<PSXPostProcessEffect>().enabled = false;
			}
		}
		else
		{
			PlayerPrefs.SetInt("PSXMode", 1);
			PSXShaderManager[] managers = Object.FindObjectsByType<PSXShaderManager>(FindObjectsSortMode.None);
			for (int i = 0; i < managers.Length; i++)
			{
				managers[i].enabled = true;
				managers[i].GetComponent<PSXPostProcessEffect>().enabled = true;
			}
		}
	}

	public void LimpingToggle(bool val)
	{
		SoundEffects.Instance.audioSource.PlayOneShot(menuClick);
		limpingToggle.isOn = val;
		if (!val)
		{
			PlayerPrefs.SetInt("Limping", 1);
		}
		else
		{
			PlayerPrefs.SetInt("Limping", 0);
		}
	}

	public void VanillaToggle(bool val)
	{
		SoundEffects.Instance.audioSource.PlayOneShot(menuClick);
		vanillaToggle.isOn = val;
		if (!val)
		{
			PlayerPrefs.SetInt("Vanilla", 0);
		}
		else
		{
			PlayerPrefs.SetInt("Vanilla", 1);
		}
	}

	public void LostToggle(bool val)
	{
		SoundEffects.Instance.audioSource.PlayOneShot(menuClick);
		lostToggle.isOn = val;
		if (!val)
		{
			PlayerPrefs.SetInt("Lost", 0);
		}
		else
		{
			PlayerPrefs.SetInt("Lost", 1);
		}
	}

	public void MoreTrapsToggle(bool val)
	{
		SoundEffects.Instance.audioSource.PlayOneShot(menuClick);
		moreTrapsToggle.isOn = val;
		if (!val)
		{
			PlayerPrefs.SetInt("MoreTraps", 0);
		}
		else
		{
			PlayerPrefs.SetInt("MoreTraps", 1);
		}
	}

	public void StalkerToggle(bool val)
	{
		SoundEffects.Instance.audioSource.PlayOneShot(menuClick);
		stalkerToggle.isOn = val;
		if (!val)
		{
			PlayerPrefs.SetInt("Stalker", 0);
		}
		else
		{
			PlayerPrefs.SetInt("Stalker", 1);
		}
	}

	public void ParanoiaToggle(bool val)
	{
		SoundEffects.Instance.audioSource.PlayOneShot(menuClick);
		paranoiaToggle.isOn = val;
		if (!val)
		{
			PlayerPrefs.SetInt("Paranoia", 0);
		}
		else
		{
			PlayerPrefs.SetInt("Paranoia", 1);
		}
	}

	public void ChangePreset(float val)
	{
		SoundEffects.Instance.audioSource.PlayOneShot(menuClick);
		if (val == -1f)
		{
			PlayerPrefs.SetInt("Preset", Random.Range(0, 5));
			presetText.text = "Item Preset Selector (random)";
		}
		if (val == 0f)
		{
			presetText.text = "Item Preset Selector (in order)";
		}
		if (val > 0f)
		{
			presetSlider.value = val;
			PlayerPrefs.SetInt("Preset", (int)val - 1);
			presetText.text = "Item Preset Selector (" + (int)val + ")";
		}
		PlayerPrefs.SetInt("PresetSlider", (int)presetSlider.value);
	}

	public void ChangeQuality(int index)
	{
		SoundEffects.Instance.audioSource.PlayOneShot(menuClick);
		index = Mathf.Clamp(index, 0, 2);
		PlayerPrefs.SetInt("Quality", index);
		QualitySettings.SetQualityLevel(index, true);
	}

	public void ChangeResolution(int index)
	{
		if (availableResolutions != null && availableResolutions.Count != 0 && index >= 0 && index < availableResolutions.Count)
		{
			Resolution resolution = availableResolutions[index];
			Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreenMode, Mathf.RoundToInt((float)resolution.refreshRateRatio.value));
			PlayerPrefs.SetInt("Resolution", index);
		}
	}

	public void ChangeVolume(float val)
	{
		volumeSlider.value = val;
		PlayerPrefs.SetFloat("Volume", val);
		AudioListener.volume = val;
	}
}

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class OptionsMenu : MonoBehaviour
{
	public bool isPaused;

	public GameObject options;

	public Slider sensSlider;

	public Slider volumeSlider;

	public Toggle musicToggle;

	public AudioSource music;

	public AudioSource chaseMusic;

	public AudioSource gameOverMusic;

	public static OptionsMenu Instance { get; private set; }

	public void Awake()
	{
		Instance = this;
	}

	public void Start()
	{
		sensSlider.value = PlayerPrefs.GetFloat("Sens", 2f);
		volumeSlider.value = PlayerPrefs.GetFloat("Volume", 1f);
		if (PlayerPrefs.GetInt("Music", 1) == 1)
		{
			musicToggle.isOn = true;
			music.Play();
			chaseMusic.Play();
		}
		else if (PlayerPrefs.GetInt("Music", 1) == 0)
		{
			musicToggle.isOn = false;
			music.Stop();
			chaseMusic.Stop();
		}
		Cursor.visible = false;
		Cursor.lockState = CursorLockMode.Locked;
		AudioListener.volume = PlayerPrefs.GetFloat("Volume", 1f);
	}

	public void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape) && !isPaused)
		{
			isPaused = true;
			options.SetActive(true);
			Cursor.visible = true;
			Cursor.lockState = CursorLockMode.None;
			gameOverMusic.Pause();
			Time.timeScale = 0f;
		}
	}

	public void ChangeSensitivity(float val)
	{
		sensSlider.value = val;
		PlayerPrefs.SetFloat("Sens", val);
	}

	public void ChangeVolume(float val)
	{
		volumeSlider.value = val;
		PlayerPrefs.SetFloat("Volume", val);
		AudioListener.volume = val;
	}

	public void Resume()
	{
		isPaused = false;
		options.SetActive(false);
		Cursor.visible = false;
		Cursor.lockState = CursorLockMode.Locked;
		Time.timeScale = 1f;
		gameOverMusic.UnPause();
	}

	public void MusicToggle(bool val)
	{
		musicToggle.isOn = val;
		if (!val)
		{
			PlayerPrefs.SetInt("Music", 0);
			music.Stop();
			chaseMusic.Stop();
		}
		else
		{
			PlayerPrefs.SetInt("Music", 1);
			music.Play();
			chaseMusic.Play();
		}
	}

	public void Menu()
	{
		Cursor.visible = true;
		Cursor.lockState = CursorLockMode.None;
		Time.timeScale = 1f;
		SceneManager.LoadScene("Menu");
	}

	public void Restart()
	{
		Cursor.visible = true;
		Cursor.lockState = CursorLockMode.None;
		Time.timeScale = 1f;
		int preset;
		if (PlayerPrefs.GetInt("PresetSlider", 0) == -1)
		{
			preset = Random.Range(0, 5);
		}
		else if (PlayerPrefs.GetInt("PresetSlider", 0) == 0)
		{
			preset = PlayerPrefs.GetInt("Preset", 0);
		}
		else
		{
			preset = PlayerPrefs.GetInt("Preset", 0) - 1;
		}
		PlayerPrefs.SetInt("Preset", preset);
		if (PlayerPrefs.GetInt("Lost", 0) == 0)
		{
			SceneManager.LoadScene("Scene");
		}
		else
		{
			SceneManager.LoadScene("Lost");
		}
	}
}

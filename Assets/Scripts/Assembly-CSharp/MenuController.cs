using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
	public GameObject menu;

	public GameObject options;

	public GameObject tips;

	public GameObject loading;

	public GameObject modifiers;

	public AudioClip menuClick;

	public PostProcessVolume PPVolume;

	public PostProcessProfile PP;

	public PostProcessProfile PPBlur;

	public void Start()
	{
		menu.SetActive(true);
		StartCoroutine(FadeInMenu());
		options.SetActive(false);
		tips.SetActive(false);
		loading.SetActive(false);
		PPVolume.sharedProfile = PP;
		Cursor.visible = true;
		Cursor.lockState = CursorLockMode.None;
		PPVolume.profile.GetSetting<VHS>().enabled.value = true;
		PPVolume.profile.GetSetting<Grain>().enabled.value = true;
		PPVolume.profile.GetSetting<ChromaticAberration>().enabled.value = true;
		ColorGrading colorGrading;
		if (PPVolume.profile.TryGetSettings<ColorGrading>(out colorGrading))
		{
			colorGrading.saturation.overrideState = true;
			colorGrading.saturation.value = -50f;
		}
	}

	public IEnumerator FadeInMenu()
	{
		return FadeIn(menu);
	}

	public IEnumerator FadeInTips()
	{
		return FadeIn(tips);
	}

	public IEnumerator FadeOutTips()
	{
		return FadeOut(tips);
	}

	public IEnumerator FadeInModifiers()
	{
		return FadeIn(modifiers);
	}

	public IEnumerator FadeOutModifiers()
	{
		return FadeOut(modifiers);
	}

	public IEnumerator FadeOutMenu()
	{
		yield return FadeOut(menu);
		options.SetActive(true);
		PPVolume.sharedProfile = PPBlur;
	}

	// The original has one compiler-generated state machine per panel; they are identical apart from the target.
	private static IEnumerator FadeIn(GameObject panel)
	{
		panel.GetComponent<CanvasGroup>().alpha = 0f;
		while (panel.GetComponent<CanvasGroup>().alpha < 1f)
		{
			panel.GetComponent<CanvasGroup>().alpha = panel.GetComponent<CanvasGroup>().alpha + Time.deltaTime * 2f;
			yield return null;
		}
		panel.GetComponent<CanvasGroup>().interactable = true;
	}

	private static IEnumerator FadeOut(GameObject panel)
	{
		panel.GetComponent<CanvasGroup>().interactable = false;
		panel.GetComponent<CanvasGroup>().alpha = 1f;
		while (panel.GetComponent<CanvasGroup>().alpha > 0f)
		{
			panel.GetComponent<CanvasGroup>().alpha = panel.GetComponent<CanvasGroup>().alpha - Time.deltaTime * 2f;
			yield return null;
		}
		panel.GetComponent<CanvasGroup>().alpha = 0f;
		panel.SetActive(false);
	}

	public void Play()
	{
		StartCoroutine(FadeOutMenu());
		StartCoroutine(FadeOutTips());
		StartCoroutine(FadeOutModifiers());
		SoundEffects.Instance.PlaySound(menuClick);
	}

	public void Back()
	{
		menu.SetActive(true);
		menu.GetComponent<CanvasGroup>().alpha = 1f;
		options.SetActive(false);
		StartCoroutine(FadeOutTips());
		StartCoroutine(FadeOutModifiers());
		PPVolume.sharedProfile = PP;
		SoundEffects.Instance.PlaySound(menuClick);
		StartCoroutine(FadeInMenu());
	}

	public void Tips()
	{
		options.SetActive(false);
		tips.SetActive(true);
		StartCoroutine(FadeInTips());
		SoundEffects.Instance.PlaySound(menuClick);
	}

	public void Modifiers()
	{
		options.SetActive(false);
		modifiers.SetActive(true);
		StartCoroutine(FadeInModifiers());
		SoundEffects.Instance.PlaySound(menuClick);
	}

	public void Loading()
	{
		tips.SetActive(false);
		loading.SetActive(true);
		SoundEffects.Instance.PlaySound(menuClick);
		StartCoroutine(LoadSceneDelayed());
	}

	public IEnumerator LoadSceneDelayed()
	{
		yield return new WaitForSeconds(0.2f);
		if (PlayerPrefs.GetInt("Lost", 0) != 0)
		{
			SceneManager.LoadScene("Lost");
		}
		else
		{
			SceneManager.LoadScene("Scene");
		}
	}

	public void Quit()
	{
		SoundEffects.Instance.PlaySound(menuClick);
		Application.Quit();
	}
}

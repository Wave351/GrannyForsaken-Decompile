using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndSceneController : MonoBehaviour
{
	public Image blackScreen;

	private void Start()
	{
		StartCoroutine(Menu());
	}

	public IEnumerator Menu()
	{
		blackScreen.CrossFadeAlpha(0f, 1f, false);
		yield return new WaitForSeconds(10f);
		blackScreen.CrossFadeAlpha(1f, 1f, false);
		yield return new WaitForSeconds(3f);
		SceneManager.LoadScene("Menu");
	}
}

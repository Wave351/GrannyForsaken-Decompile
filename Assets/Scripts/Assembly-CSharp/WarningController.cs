using UnityEngine;
using UnityEngine.SceneManagement;

public class WarningController : MonoBehaviour
{
	public void QuitGame()
	{
		Application.Quit();
	}

	public void ContinueGame()
	{
		SceneManager.LoadScene("Menu");
	}
}

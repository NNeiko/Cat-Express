using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManager : MonoBehaviour
{
    public string SceneName;

    public void LoadScene()
    {
        Time.timeScale = 1f;
        PauseMenu.isPaused = false;
        UnityEngine.SceneManagement.SceneManager.LoadScene(SceneName);
    }

    public void LoadSceneWithTransition()
    {
        if (SceneTransisiInstance == null)
        {
            SceneTransisiInstance = FindAnyObjectByType<SceneTransisi>();
        }

        Time.timeScale = 1f;
        PauseMenu.isPaused = false;
        StartCoroutine(LoadSceneAfterTransition());
    }

    private SceneTransisi SceneTransisiInstance;

    private System.Collections.IEnumerator LoadSceneAfterTransition()
    {
        if (SceneTransisiInstance != null)
        {
            yield return StartCoroutine(SceneTransisiInstance.Transisi());
        }

        UnityEngine.SceneManagement.SceneManager.LoadScene(SceneName);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        PauseMenu.isPaused = false;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Application.Quit();

    }
}

using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManager : MonoBehaviour
{
    public string SceneName;

    public void SceneLoader()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(SceneName);
    }


    public void RestartGame()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        //PauseMenu.isGameOver = false;
        UnityEngine.SceneManagement.SceneManager.LoadScene(name);
    }
}

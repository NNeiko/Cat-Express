using UnityEngine;
//using UnityEngine.SceneManagement;

public class SceneManager : MonoBehaviour
{
    public string SceneName;

    public void SceneLoader()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(SceneName);
    }
}

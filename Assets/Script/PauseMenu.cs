using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    [SerializeField]private MonoBehaviour[] scriptsToDisable;

    [Header("Pause Button")]
    [SerializeField]private GameObject PausePanel;
    [SerializeField]private GameObject PauseBtn;
    public static bool isPaused;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // if (PausePanel != null) PausePanel.SetActive(false);
        // isPaused = false;
    }

    // Update is called once per frame
    void Update()
    {
        // if (TutorialMenu.IsTutorialOpen)
        // {
        //     return;
        // }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Resume()
    {
        Time.timeScale = 1f;
        if (PausePanel != null) PausePanel.SetActive(false);
        Debug.Log("Tombol Pause false");
        isPaused=false;
    }

    public void Pause()
    {
        Time.timeScale = 0f;
        if (PausePanel != null) PausePanel.SetActive(true);
        Debug.Log("Tombol Pause true");
        isPaused=true;
    }
}

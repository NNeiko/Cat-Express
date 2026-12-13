using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("daftar panel UI")]
    public GameObject mainMenuPanel;
    public GameObject levelSelectionPanel;
    public GameObject settingsPanel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ShowMainMenu();
    }

    // Update is called once per frame
    public void ShowMainMenu()
    {
        CloseAllpanel();
        mainMenuPanel.SetActive(true);
    }

    public void ShowLevelSelect()
    {
        CloseAllpanel();
        levelSelectionPanel.SetActive(true);
    }

    public void ShowSettings()
    {
        CloseAllpanel();
        settingsPanel.SetActive(true);
    }

    private void CloseAllpanel()
    {
        mainMenuPanel.SetActive(false);
        levelSelectionPanel.SetActive(false);
        settingsPanel.SetActive(false);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}

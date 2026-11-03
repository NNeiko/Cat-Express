using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    // public playerHeart playerHeart;
    // public DropZone dropZone;       

    [SerializeField] private GameObject WinPanel;
    [SerializeField] private GameObject LosePanel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        WinPanel.SetActive(false);
        LosePanel.SetActive(false);

        Time.timeScale = 1f; // Resume the game
    }

    public void WinGame()
    {
        WinPanel.SetActive(true);
        Time.timeScale = 0f; // Pause the game

    }

    public void LoseGame()
    {
        LosePanel.SetActive(true);
        Time.timeScale = 0f; // Pause the game
        //playerHeart.Update();
    }
}

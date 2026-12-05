using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using System.Threading;
using UnityEngine.UI;
using System;

public class GameManager : MonoBehaviour
{
    [Header("Panel")]
    [SerializeField] private GameObject WinPanel;
    [SerializeField] private GameObject LosePanel;
    [SerializeField] private TextMeshProUGUI FinishTimeWinText;
    [SerializeField] private TextMeshProUGUI FinishTimeLoseText;
    [Header("Timer")]
    [SerializeField] private TextMeshProUGUI TimerText;
    public float WaktuBerjalan;
    public bool TimerAktif = true;

    [Header("Star Target")]
    public float TreeStar = 90f;
    public float TwoStar = 120f;
    public float OneStar = 200f;

    [Header("Star icon")]
    [SerializeField] private Image[] StarImage;
    [SerializeField] private Sprite FullSpriteStar;
    [SerializeField] private Sprite EmptySpriteStar;
    

    private void Awake()
    {
        Time.timeScale = 1f;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        WinPanel.SetActive(false);
        LosePanel.SetActive(false);
    }

    void Update()
    {
        if(TimerAktif)
        {
            WaktuBerjalan += Time.deltaTime;
            TampilkanWaktu();
        }        
    }

    public void WinGame()
    {
        WinPanel.SetActive(true);
        Time.timeScale = 0f; // Pause the game
        FinishLevel();

    }

    public void LoseGame()
    {
        LosePanel.SetActive(true);
        Time.timeScale = 0f; // Pause the game
        FinishTimeLoseText.text = "Time: " + TimerText.text;
        //playerHeart.Update();
    }

    public void TampilkanWaktu()
    {
        int Menit = Mathf.FloorToInt(WaktuBerjalan / 60);
        int Detik = Mathf.FloorToInt(WaktuBerjalan % 60);

        TimerText.text = string.Format("{0:00}:{1:00}", Menit, Detik);
    }

    public void FinishLevel()
    {
        TimerAktif = false;

        int StarLearn = KalkulasiStar(WaktuBerjalan);

        FinishTimeWinText.text = "Time: " + TimerText.text;
        Debug.Log("Level selesai" + WaktuBerjalan + "Detik. Mendapatkan " + StarLearn);
        //WinGame();
    }

    private int KalkulasiStar(float FinalTime)
    {
        int starCount;
        if (FinalTime <= TreeStar)
        {
            starCount = 3;
        }
        else if (FinalTime <= TwoStar)
        {
            starCount = 2;
        }
        else if (FinalTime >= OneStar)
        {
            starCount = 1;
        }
        else
        {
            return 0;
        }

        for (int i = 0; i < StarImage.Length; i++)
        {
            StarImage[i].sprite = i < starCount ? FullSpriteStar : EmptySpriteStar;
        }

        return starCount;
    }
}

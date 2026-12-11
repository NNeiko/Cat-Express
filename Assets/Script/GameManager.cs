using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Level Identity")]
    [SerializeField] private int currentLevelIndex = 1; // Sesuaikan di Inspector per scene

    [Header("Panel")]
    [SerializeField] private GameObject WinPanel;
    [SerializeField] private GameObject LosePanel;
    [SerializeField] private TextMeshProUGUI FinishTimeWinText;
    [SerializeField] private TextMeshProUGUI FinishTimeLoseText;
    
    [Header("Timer")]
    [SerializeField] private TextMeshProUGUI TimerText;
    public float WaktuBerjalan;
    public bool TimerAktif = true;

    [Header("Star Target (Detik)")]
    public float ThreeStar = 90f;
    public float TwoStar = 120f;
    public float OneStar = 200f;

    [Header("Star Icon")]
    [SerializeField] private Image[] StarImage;
    [SerializeField] private Sprite FullSpriteStar;
    [SerializeField] private Sprite EmptySpriteStar;

    private bool isGameEnded = false;

    private void Awake()
    {
        Time.timeScale = 1f;
    }

    private void Start()
    {
        WinPanel.SetActive(false);
        LosePanel.SetActive(false);
    }

    private void Update()
    {
        if (TimerAktif)
        {
            WaktuBerjalan += Time.deltaTime;
            TampilkanWaktu();
        }        
    }

    public void WinGame()
    {
        if (isGameEnded) return;
        isGameEnded = true;

        FinishLevel();
        WinPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void LoseGame()
    {
        if (isGameEnded) return;
        isGameEnded = true;

        TimerAktif = false;
        LosePanel.SetActive(true);
        Time.timeScale = 0f;
        FinishTimeLoseText.text = "Time: " + TimerText.text;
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

        int starsEarned = KalkulasiStar(WaktuBerjalan);

        // Simpan jumlah bintang & buka level berikutnya untuk Level Select
        LevelSelectManager.CompleteLevel(currentLevelIndex, starsEarned);

        FinishTimeWinText.text = "Time: " + TimerText.text;
        Debug.Log($"Level {currentLevelIndex} selesai dalam {WaktuBerjalan:F1} detik. Mendapatkan {starsEarned} bintang.");
    }

    private int KalkulasiStar(float finalTime)
    {
        int starCount;

        if (finalTime <= ThreeStar)
        {
            starCount = 3;
        }
        else if (finalTime <= TwoStar)
        {
            starCount = 2;
        }
        else
        {
            starCount = 1; // Semua waktu di atas TwoStar tetap dapat minimal 1 bintang karena berhasil menang
        }

        for (int i = 0; i < StarImage.Length; i++)
        {
            StarImage[i].sprite = i < starCount ? FullSpriteStar : EmptySpriteStar;
        }

        return starCount;
    }
}
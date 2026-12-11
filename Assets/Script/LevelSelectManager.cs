using UnityEngine;

public class LevelSelectManager : MonoBehaviour
{
    [SerializeField] private LevelButtonUI[] levelButtons;

    private void Start()
    {
        RefreshAllLevels();
    }

    public void RefreshAllLevels()
    {
        // Level 1 default terbuka (1 = terbuka, 0 = terkunci)
        int highestUnlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);

        foreach (LevelButtonUI btn in levelButtons)
        {
            bool isUnlocked = btn.levelIndex <= highestUnlockedLevel;
            int stars = PlayerPrefs.GetInt($"Level_{btn.levelIndex}_Stars", 0);

            btn.SetupLevel(isUnlocked, stars);
        }
    }

    // Panggil fungsi ini dari dalam gameplay saat level selesai
    public static void CompleteLevel(int currentLevelIndex, int starsEarned)
    {
        // Simpan bintang hanya jika rekor baru lebih tinggi dari sebelumnya
        int previousStars = PlayerPrefs.GetInt($"Level_{currentLevelIndex}_Stars", 0);
        if (starsEarned > previousStars)
        {
            PlayerPrefs.SetInt($"Level_{currentLevelIndex}_Stars", starsEarned);
        }

        // Buka level berikutnya
        int highestUnlocked = PlayerPrefs.GetInt("UnlockedLevel", 1);
        if (currentLevelIndex + 1 > highestUnlocked)
        {
            PlayerPrefs.SetInt("UnlockedLevel", currentLevelIndex + 1);
        }

        PlayerPrefs.Save();
    }
}
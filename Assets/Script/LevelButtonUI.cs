using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class LevelButtonUI : MonoBehaviour
{
    [Header("Identitas Level")]
    public int levelIndex; // Isi 1 untuk Level 1, 2 untuk Level 2, dst.
    public string sceneName; // Nama scene tujuan

    [Header("Referensi UI")]
    [SerializeField] private Button button;
    [SerializeField] private Image boardImage;
    [SerializeField] private TMP_Text levelNumberText;
    [SerializeField] private GameObject starsContainer;
    [SerializeField] private Image[] starImages; 
    [SerializeField] private SceneTransisi sceneTransisi;

    [Header("Aset Sprite")]
    [SerializeField] private Sprite unlockedBoardSprite;
    [SerializeField] private Sprite lockedBoardSprite;
    [SerializeField] private Sprite activeStarSprite;
    [SerializeField] private Sprite emptyStarSprite;

    public void SetupLevel(bool isUnlocked, int starsEarned)
    {
        // 1. Atur interaksi tombol & sprite papan
        button.interactable = isUnlocked;
        boardImage.sprite = isUnlocked ? unlockedBoardSprite : lockedBoardSprite;

        // 2. Matikan nomor level & bintang jika terkunci
        levelNumberText.gameObject.SetActive(isUnlocked);
        starsContainer.SetActive(isUnlocked);

        if (isUnlocked)
        {
            levelNumberText.text = levelIndex.ToString();

            // 3. Atur tampilan 3 bintang
            for (int i = 0; i < starImages.Length; i++)
            {
                starImages[i].sprite = (i < starsEarned) ? activeStarSprite : emptyStarSprite;
            }
        }
    }

    public void LoadLevelScene()
    {
        if (!string.IsNullOrEmpty(sceneName) &&
            (sceneTransisi == null || !sceneTransisi.IsTransitioning))
        {
            StartCoroutine(LoadLevelWithTransition());
        }
    }

    private IEnumerator LoadLevelWithTransition()
    {
        if (sceneTransisi != null)
        {
            yield return StartCoroutine(sceneTransisi.Transisi());
        }

        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
    }
}
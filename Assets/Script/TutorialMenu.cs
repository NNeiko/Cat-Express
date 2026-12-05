using UnityEngine;

public class TutorialMenu : MonoBehaviour
{
     [SerializeField]private MonoBehaviour[] scriptsToDisable;

    [SerializeField]private GameObject tutorialPanel;
     public static bool IsTutorialOpen { get; private set; }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (tutorialPanel != null) tutorialPanel.SetActive(true);
        Time.timeScale = 0f;
         IsTutorialOpen = true;
        //scriptsToDisable = FindObjectsOfType<MonoBehaviour>();
        //Debug.Log("Tutorial Panel aktif");
        
    }

    // // Update is called once per frame
    // void Update()
    // {
        
    // }

    public void CloseTutorialPanel()
    {
        if (tutorialPanel != null) tutorialPanel.SetActive(false);
        Time.timeScale = 1f;
        IsTutorialOpen = false;
        //Debug.Log("Tutorial Panel tidak aktif");
        
    }
}

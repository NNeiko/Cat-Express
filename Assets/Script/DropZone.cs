using UnityEngine;
using System.Collections;
using TMPro;
using System.Collections.Generic;

// DropZone: area tempat sampah bisa disimpan atau ditaruh ke tujuan.
public class DropZone : MonoBehaviour
{
    [Header("Script Terhubung")]
    public GameManager GameManager;
    public TextNotify TextNotify;
    public LevelSelectManager LevelSelectManager;

    [Header("player Script")]
    public PlayerMovement playerMovement;
    [Header("Drop Zone")]
    public TextMeshProUGUI trashCountText;
    [Header("Inventory")]
    public List<GameObject> carryTrash = new List<GameObject>();
    public int maxTrash = 5;

    void Start()
    {
    }

    void Awake()
    {
        UpdateUI();
    }

    void Update()
    {
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        PlayerMovement player = other.GetComponent<PlayerMovement>();
        if (player == null || player.PlayerTake.Count == 0)
        {
            return;
        }

        int deliveredTrash = player.PlayerTake.Count;

        for (int i = player.PlayerTake.Count - 1; i >= 0; i--)
        {
            GameObject trash = player.PlayerTake[i];
            if (trash != null)
            {
                carryTrash.Add(trash);
            }
        }

        if (carryTrash.Count == maxTrash)
        {
            //Debug.Log("Sampah penuh! Silakan buang sampah di tempat lain.");
            GameManager.WinGame();
        }

        player.PlayerTake.Clear();
        player.UpdateCarryCountUI();
        UpdateUI();
        //Debug.Log("sampah tersimpan di truk: " + deliveredTrash);
        TextNotify.ShowNotify("+" + deliveredTrash);
        
    }

    public void AddTrash(GameObject Trash)
    {
        carryTrash.Add(Trash);
        UpdateUI();
        Debug.Log("Masuk");
        
    }

    public void UpdateUI()
    {
        if (trashCountText != null)
        {
            trashCountText.text = "COLLECTION = " + carryTrash.Count + "/" + maxTrash;
        }
    }
}

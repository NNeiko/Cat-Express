using UnityEngine;
using System.Collections;
using System.Collections.Generic;

// playerHeart: menampilkan ikon hati dan memicu kondisi mati saat nyawa habis.
public class playerHeart : MonoBehaviour
{
    [Header("Script Terkena Damage")]
    public PlayerBounce PlayerBounce;
    public PlayerMovement PlayerMovement;
    public GameManager GameManager;

    private bool isDead = false;

    [Header("UI")]
    public GameObject[] HeartIcon;
    public Sprite heartEmpty;

    void Start()
    {
        PlayerMovement = GetComponent<PlayerMovement>();
    }

    // Update tampilan hati tiap frame.
    public void Update()
    {
        if (PlayerBounce == null || HeartIcon == null) return;
        
        for (int i = 0; i < HeartIcon.Length; i++)
        {
            if(i < PlayerBounce.currentHeart)
            {
                HeartIcon[i].SetActive(true);
            }
            else
            {
                HeartIcon[i].SetActive(false);
                replaceHeartIcon(i);
            }
        }
        if (PlayerBounce.currentHeart <= 0)
        {
            PlayerMovement.gameObject.SetActive(false);
            Die();
            GameManager.LoseGame();
        }
    }

    // Player mati saat nyawa habis.
    public void Die()
    {
        if (isDead)return;
        isDead = true;
        Debug.Log("player mati");


    }

    // Ubah ikon hati yang sudah habis menjadi hati kosong.
    void replaceHeartIcon(int index)
    {
        if (index < 0 || index >= HeartIcon.Length) return;
        HeartIcon[index].GetComponent<SpriteRenderer>().sprite = heartEmpty;
    }
}

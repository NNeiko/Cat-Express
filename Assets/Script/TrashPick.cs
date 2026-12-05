using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;


// TrashPickUp: menangani saat sampah diambil oleh player.
public class TrashPickUp : MonoBehaviour
{
    [Tooltip("sprite sampah full")]
    private SpriteRenderer trashFull;
    private TextMeshProUGUI InventoriFullText;

    [Tooltip("sprite sampah kosong")]
    public Sprite trash;
    public GameObject BagIndikator;

    private bool isPickedUp;

    void Start()
    {
        trashFull = GetComponent<SpriteRenderer>();
        //BagIndikator = GetComponent<GameObject>();
    }

    void Update()
    {

    }

    // Cek player, kapasitas, lalu simpan sampah.
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        if (isPickedUp)
        {
            return;
        }

        PlayerMovement player = other.GetComponent<PlayerMovement>();
        if (player == null)
        {
            return;
        }

        if (!player.CanCarryMoreTrash())
        {
            //InventoriFullText.text= "Inventori Full 3/3";
            // float Time = 2f;
            Debug.Log("Inventory penuh, sampah tidak bisa diambil.");
            return;
        }

        player.AddTrash(gameObject);
        replaceTrashSprite();

        Collider2D trashCollider = GetComponent<Collider2D>();
        if (trashCollider != null)
        {
            trashCollider.enabled = false;
        }

        isPickedUp = true;
        Debug.Log("Trash Picked Up");
    }

    // Ubah tampilan sampah jadi kosong.
    void replaceTrashSprite()
    {
        if (trashFull != null && trash != null)
        {
            trashFull.sprite = trash;
            BagIndikator.SetActive(false);
        }
    }
}


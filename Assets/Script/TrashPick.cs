using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;


// TrashPickUp: menangani saat sampah diambil oleh player.
public class TrashPickUp : MonoBehaviour
{
    [Tooltip("sprite sampah full")]
    private SpriteRenderer trashFull;
    private TextMeshProUGUI InventoriFullText;

    [Header("Text Messages")]
    [SerializeField] private TextMeshProUGUI HandFullText;

    [Tooltip("sprite sampah kosong")]
    public Sprite trash;
    public GameObject BagIndikator;



    private bool isPickedUp;
    private static float handFullMessageUntil;

    void Start()
    {
        trashFull = GetComponent<SpriteRenderer>();
        if (HandFullText == null)
        {
            HandFullText = GetComponentInChildren<TextMeshProUGUI>(true);
        }

        if (HandFullText != null)
        {
            HandFullText.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (HandFullText != null
            && HandFullText.gameObject.activeSelf
            && Time.time >= handFullMessageUntil)
        {
            HandFullText.gameObject.SetActive(false);
        }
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
            if (HandFullText != null)
            {
                HandFullText.text = "Your Hand Full!!" + player.PlayerTake.Count + "/" + player.maxTrash;
                HandFullText.gameObject.SetActive(true);
                HandFullText.enabled = true;
                handFullMessageUntil = Time.time + 2f;
            }
            else
            {
                Debug.LogWarning("Hand Full Text belum di-assign pada TrashPickUp.", this);
            }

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
            if (BagIndikator != null)
            {
                BagIndikator.SetActive(false);
            }
        }
    }
}

using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

// PlayerMovement: mengatur gerakan, cek tanah, dan inventori sampah player.
public class PlayerMovement : MonoBehaviour
{
    [Header("Player Movement")]
    public float horiForce;
    public float vertForce;
    public float maxVelocity;

    public float walkGrounded = 2f;
    public float groundAcceleration = 10f;
    private Vector2 movement;
    private bool liftInput;
    private Rigidbody2D rb2d;

    [Header("Player Ground Detection")]
    public bool grounded;
    public LayerMask layerMask;
    public Transform grdDetector;
    public float grdDetectorrad;

    [Header("Inventory")]
    public List<GameObject> PlayerTake = new List<GameObject>();
    [SerializeField] private TextMeshProUGUI carryCountText;
    public int carryReset = 0;
    public int maxTrash = 5;
    public DropZone dropZone;

    [Header("Stamina")]
    //public float maxStamina = 100f;
    //public float currentStamina;
    //public float staminaRecoveryRate;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip pickSound;
    public AudioClip flySound;
    [SerializeField] private AudioSource flyAudioSource;

    [Header("UI")]
    public TextMeshProUGUI trashCountText;

    [Header("Animation")]
    [SerializeField] private Animator animator;

    private void Awake()
    {
        rb2d = GetComponent<Rigidbody2D>();
        rb2d.interpolation = RigidbodyInterpolation2D.Interpolate;
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
        //currentStamina = maxStamina;
        UpdateUI();
    }

    private void Update()
    {
        Move();
        Fly();
        UpdateAnimation();
    }

    private void FixedUpdate()
    {
        grounded = Physics2D.OverlapCircle(grdDetector.position, grdDetectorrad, layerMask);

        if(grounded)
        {
            float targetSpeedX = movement.x * walkGrounded;
            // Batasi momentum udara saat mendarat agar walkGrounded langsung mengendalikan kecepatan di tanah.
            float groundSpeedX = Mathf.Clamp(rb2d.linearVelocity.x, -walkGrounded, walkGrounded);
            // Akselerasi bertahap membuat mulai dan berhenti berjalan terasa lebih halus.
            float smoothX = Mathf.MoveTowards(
                groundSpeedX,
                targetSpeedX,
                groundAcceleration * Time.fixedDeltaTime);
            rb2d.linearVelocity = new Vector2(smoothX, rb2d.linearVelocity.y);
            bool isRunning = movement.x != 0f;
        }
        else
        {
            // Gaya horizontal cukup diberikan sekali per physics tick agar kontrol udara tidak kaku.
            rb2d.AddForce(new Vector2(movement.x * horiForce, 0f), ForceMode2D.Force);
            float limitAirX = Mathf.Clamp(rb2d.linearVelocity.x, -maxVelocity, maxVelocity);
            rb2d.linearVelocity = new Vector2(limitAirX, rb2d.linearVelocity.y);
        }

        // Dorongan rotor dijalankan bersama simulasi fisika dan dibatasi agar naik/turun tetap terkendali.
        if (liftInput)
        {
            rb2d.AddForce(Vector2.up * vertForce, ForceMode2D.Force);
        }

        rb2d.linearVelocity = new Vector2(
            rb2d.linearVelocity.x,
            Mathf.Clamp(rb2d.linearVelocity.y, -maxVelocity, maxVelocity));
    }

    private void OnDrawGizmos()
    {
        if (grdDetector == null)
        {
            return;
        }

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(grdDetector.position, grdDetectorrad);
    }

    // public void AddStamina(float amount)
    // {
    //     currentStamina += amount;
    //     currentStamina = Mathf.Clamp(currentStamina, 0f, maxStamina);
    // }

    void Move()
    {
        float inputX = Input.GetAxisRaw("Horizontal");
        movement.x = inputX;

        if (movement.x > 0f)
            transform.localScale = new Vector3(1f, 1f);
        else if (movement.x < 0f)
        transform.localScale = new Vector3(-1f, 1f);

    }

    void Fly()
    {
        liftInput = Input.GetKey(KeyCode.Space);

        if (Input.GetKeyDown(KeyCode.Space) && audioSource != null && flySound != null)
        {
            AudioSource selectedFlyAudioSource = flyAudioSource != null ? flyAudioSource : audioSource;
            selectedFlyAudioSource.Stop();
            selectedFlyAudioSource.clip = flySound;
            selectedFlyAudioSource.Play();
        }
    }
    
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Trash"))
        {
            Debug.Log("Trash pick");
        }
    }

    public bool CanCarryMoreTrash()
    {
        return PlayerTake.Count < maxTrash;
    }

    public void AddTrash(GameObject trash)
    {
        if (trash == null || PlayerTake.Contains(trash))
        {
            return;
        }

        PlayerTake.Add(trash);
        UpdateCarryCountUI();
        
        if (audioSource != null && pickSound != null)
        {
            audioSource.PlayOneShot(pickSound);
        }
        //carry trash kembali ke 0 ketika sampah masuk di truk
        //Debug.Log("PlayerTake.Count: " + PlayerTake.Count + ", maxTrash: " + maxTrash);
    }

    public void UpdateCarryCountUI()
    {
        if (carryCountText != null)
        {
            carryCountText.text = "HAND = " + PlayerTake.Count + "/" + maxTrash;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if(other.CompareTag("DropZone") && carryReset >= maxTrash)
        {
            resetCarryCount();
            UpdateUI();
        }
    }

    private void resetCarryCount()
    {
        carryReset = 0;
        UpdateUI();
        Debug.Log("reset berhasil");
    }



    public void RemoveCarriedTrash()
    {
        for (int i = PlayerTake.Count - 1; i >= 0; i--)
        {
            if (PlayerTake[i] != null)
            {
                GameObject trashObject = PlayerTake[i];
                PlayerTake.RemoveAt(i);

                if (trashObject.CompareTag("Trash"))
                {
                    Destroy(trashObject);
                    // PlayerTake.Clear();
                }
            }
        }
    }


    public void UpdateUI()
    {
        if (trashCountText != null)
        {
            trashCountText.text = GameObject.FindGameObjectsWithTag("Indikator").Length.ToString();
        }
    }

    public void UpdateAnimation()
    {
        if (animator == null) return;
        // 2. Update isFly (bernilai true jika karakter sedang TIDAK di tanah)
        bool isFlying = !grounded;
        animator.SetBool("_IsFly", isFlying);
    }

        // void OnTriggerEnter2D(Collider2D other)
    // {
    //     if (other.CompareTag("DropZone"))
    //     {
    //         dropZone = other.GetComponent<DropZone>();
    //         if (dropZone != null)
    //         {
    //             dropZone.AddTrash(gameObject);
    //             RemoveCarriedTrash();
    //             UpdateUI();
    //         }
    //     }
    // }
}

using UnityEngine;

// BackgroungController: membuat efek parallax pada background.
public class BackgroungController : MonoBehaviour
{
    // startPos menyimpan posisi awal background untuk menghitung pergeseran berdasarkan kamera.
    private float startPos;
    private float slideOffset;

    // cam adalah kamera utama, ParallaxSpeed menentukan seberapa cepat background mengikuti kamera.
    [SerializeField]private GameObject cam;
    [SerializeField]private float ParallaxSpeed;
    public float SlideSpeed = 0.5f;
    public float width = 20f;
    

    // Start menyimpan posisi awal background saat scene dimulai.
    void Start()
    {
        startPos = transform.position.x;
    
    }

    void Update()
    {
        slideOffset -= SlideSpeed * Time.deltaTime;
        if (width > 0f)
        {
            slideOffset = -Mathf.Repeat(-slideOffset, width);
        }
    }

    // FixedUpdate menghitung jarak background berdasarkan posisi kamera dan kecepatan parallax.
    void FixedUpdate()
    {
        float distance = cam.transform.position.x * ParallaxSpeed;
        transform.position = new Vector3(startPos + distance + slideOffset, transform.position.y, transform.position.z);
    }
}

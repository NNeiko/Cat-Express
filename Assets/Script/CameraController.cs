using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// CameraController: mengikuti posisi player agar kamera tetap fokus.
public class CameraController : MonoBehaviour
{
    // player adalah target yang akan diikuti kamera.
    public GameObject player;

    // offset menentukan jarak camera dari player, sedangkan offsetSmoothing membuat follow terasa halus.
    public float offset;
    public float offsetSmoothing;
    [SerializeField] private bool useXBounds;
    [SerializeField] private float minX;
    [SerializeField] private float maxX;
    private Vector3 playerPosition;

    // Start biasanya kosong karena follow kamera dilakukan dari Update.
    void Start()
    {
        
    }

    // Update menghitung posisi target kamera berdasarkan posisi player dan arah hadap player.
    void Update()
    {
        playerPosition = new Vector3(player.transform.position.x, transform.position.y, transform.position.z);

        if(player.transform.localScale.x > 0f)
        {
            playerPosition = new Vector3(playerPosition.x + offset, playerPosition.y, playerPosition.z);
        }
        else
        {
            playerPosition = new Vector3(playerPosition.x - offset, playerPosition.y, playerPosition.z);
        }

        if (useXBounds)
        {
            playerPosition.x = Mathf.Clamp(playerPosition.x, minX, maxX);
        }

        transform.position = Vector3.Lerp(transform.position, playerPosition, offsetSmoothing * Time.deltaTime);

        if (useXBounds)
        {
            Vector3 boundedPosition = transform.position;
            boundedPosition.x = Mathf.Clamp(boundedPosition.x, minX, maxX);
            transform.position = boundedPosition;
        }
    }
}
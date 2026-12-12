using UnityEngine;

public class Obstacle : MonoBehaviour
{
    private PlayerBounce playerBounce;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerBounce = FindAnyObjectByType<PlayerBounce>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playerBounce.DamageHit(0);
            //Debug.LogError("Player terkena obstacle, nyawa berkurang 1");
        }
    }
}
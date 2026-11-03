using UnityEngine;
using System.Collections;

// PlayerBounce: mengatur nyawa dan pantulan saat player menabrak dinding.
public class PlayerBounce : MonoBehaviour
{
    public int maxHeart = 5;
    public int currentHeart;

    private Rigidbody2D rb2d;

    public float bounceForce = 5f;
    private Vector2 lastVelocity;

    void Awake()
    {
        rb2d = GetComponent<Rigidbody2D>();
        currentHeart = maxHeart;
    }

    void Update()
    {
        lastVelocity = rb2d.linearVelocity;
    }

    // Saat nabrak wall, pantulkan dan kurangi nyawa.
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            Vector2 normal = collision.contacts[0].normal;
            
            if (Mathf.Abs(normal.x) > 0.5f)
            {                
                Vector2 bounchDirection = Vector2.Reflect(lastVelocity.normalized, normal);        
                rb2d.linearVelocity = bounchDirection * Mathf.Max(lastVelocity.magnitude, bounceForce); 

                DamageHit(1);
            }
        }
    }

    void DamageHit(int damage)
    {
        currentHeart -= damage;
    }
}
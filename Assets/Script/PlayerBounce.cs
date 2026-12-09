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

    [Header("Juice Settings")]
    public float shakeDuration = 0.1f;
    public float shakeMagnitude = 0.1f;
    public float hitStopDuration = 0.08f;

    private Coroutine hitStopCoroutine;
    private float previousTimeScale;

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
        if (!collision.gameObject.CompareTag("Wall") || collision.contactCount == 0)
            return;

        Vector2 normal = collision.GetContact(0).normal;
        Vector2 velocityAfterHit = lastVelocity;

        if (Mathf.Abs(normal.x) > 0.5f || normal.y < -0.5f)
        {
            Vector2 bounceDirection = Vector2.Reflect(lastVelocity.normalized, normal);
            velocityAfterHit = bounceDirection * Mathf.Max(lastVelocity.magnitude, bounceForce);
            DamageHit(1);
            
        FlashEffect effect = GetComponentInChildren<FlashEffect>();
        if (effect != null)
            effect.Flash();
        else
            Debug.LogWarning("PlayerBounce tidak menemukan FlashEffect pada Player atau child-nya.", this);

        if (CameraShake.Instance != null)
            CameraShake.Instance.Shake(shakeDuration, shakeMagnitude);

        if (hitStopCoroutine == null)
            hitStopCoroutine = StartCoroutine(HitStop(velocityAfterHit));
        }

    }

    private IEnumerator HitStop(Vector2 velocityAfterHit)
    {
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        rb2d.linearVelocity = Vector2.zero;

        yield return new WaitForSecondsRealtime(hitStopDuration);

        Time.timeScale = previousTimeScale;
        rb2d.linearVelocity = velocityAfterHit;
        hitStopCoroutine = null;
    }

    private void OnDisable()
    {
        if (hitStopCoroutine == null)
            return;

        StopCoroutine(hitStopCoroutine);
        hitStopCoroutine = null;
        Time.timeScale = previousTimeScale;
    }

    public void DamageHit(int damage)
    {
        currentHeart -= damage;
    }
}
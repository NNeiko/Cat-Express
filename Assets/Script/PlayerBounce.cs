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

    [Header("Invulnerability")]
    [Min(0f)] public float invulnerabilityDuration = 1.5f;
    [Range(0f, 1f)] public float invulnerabilityOpacity = 0.5f;

    private Coroutine hitStopCoroutine;
    private Coroutine invulnerabilityCoroutine;
    private SpriteRenderer[] spriteRenderers;
    private float[] originalAlphas;
    private bool isInvulnerable;
    private float previousTimeScale;

    void Awake()
    {
        rb2d = GetComponent<Rigidbody2D>();
        currentHeart = maxHeart;
        spriteRenderers = GetComponentsInChildren<SpriteRenderer>(true);
        originalAlphas = new float[spriteRenderers.Length];
        for (int i = 0; i < spriteRenderers.Length; i++)
            originalAlphas[i] = spriteRenderers[i].color.a;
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
            if (DamageHit(1))
            {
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
        if (hitStopCoroutine != null)
        {
            StopCoroutine(hitStopCoroutine);
            hitStopCoroutine = null;
            Time.timeScale = previousTimeScale;
        }

        if (invulnerabilityCoroutine != null)
        {
            StopCoroutine(invulnerabilityCoroutine);
            invulnerabilityCoroutine = null;
        }

        SetInvulnerabilityOpacity(false);
        isInvulnerable = false;
    }

    public bool DamageHit(int damage)
    {
        if (damage <= 0 || isInvulnerable)
            return false;

        currentHeart -= damage;
        isInvulnerable = true;
        SetInvulnerabilityOpacity(true);
        invulnerabilityCoroutine = StartCoroutine(ResetInvulnerability());
        return true;
    }

    private IEnumerator ResetInvulnerability()
    {
        yield return new WaitForSeconds(invulnerabilityDuration);
        SetInvulnerabilityOpacity(false);
        isInvulnerable = false;
        invulnerabilityCoroutine = null;
    }

    private void SetInvulnerabilityOpacity(bool enabled)
    {
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            if (spriteRenderers[i] == null)
                continue;

            Color color = spriteRenderers[i].color;
            color.a = enabled ? originalAlphas[i] * invulnerabilityOpacity : originalAlphas[i];
            spriteRenderers[i].color = color;
        }
    }
}
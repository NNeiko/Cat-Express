using UnityEngine;
using System.Collections;

// PlayerBounce: mengatur nyawa, damage saat mendarat, dan pantulan saat menabrak dinding.
public class PlayerBounce : MonoBehaviour
{
    public int maxHeart = 5;
    public int currentHeart;

    private Rigidbody2D rb2d;

    public float bounceForce = 5f;
    private Vector2 lastVelocity;

    [Header("Fall Damage")]
    [Min(0f)] public float fallDamageVelocity = 7f;

    [Header("Juice Settings")]
    public float shakeDuration = 0.1f;
    public float shakeMagnitude = 0.1f;
    public float hitStopDuration = 0.08f;

    [Header("Invulnerability")]
    [Min(0f)] public float invulnerabilityDuration = 1.5f;
    [Range(0f, 1f)] public float invulnerabilityOpacity = 0.5f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip hitSound;

    private Coroutine hitStopCoroutine;
    private Coroutine invulnerabilityCoroutine;
    private SpriteRenderer[] spriteRenderers;
    private float[] originalAlphas;
    private bool isInvulnerable;
    private float previousTimeScale;
    private float hitSoundCooldownUntil;

    void Awake()
    {
        rb2d = GetComponent<Rigidbody2D>();
        currentHeart = maxHeart;
        spriteRenderers = GetComponentsInChildren<SpriteRenderer>(true);
        originalAlphas = new float[spriteRenderers.Length];
        for (int i = 0; i < spriteRenderers.Length; i++)
            originalAlphas[i] = spriteRenderers[i].color.a;

                // Mengambil komponen AudioSource secara otomatis jika belum diisi di Inspector
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    void Update()
    {
        lastVelocity = rb2d.linearVelocity;
    }

    // Saat nabrak wall, pantulkan dan kurangi nyawa.
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.contactCount == 0)
            return;

        bool fallDamageApplied = TryApplyFallDamage(collision);
        if (fallDamageApplied)
        {
            Vector2 bounceVelocity = new Vector2(
                lastVelocity.x,
                Mathf.Max(Mathf.Abs(collision.relativeVelocity.y), bounceForce));
            PlayDamageEffects(bounceVelocity);
        }

        if (!collision.gameObject.CompareTag("Wall"))
            return;

        Vector2 normal = collision.GetContact(0).normal;
        Vector2 velocityAfterHit = lastVelocity;
        bool wallDamageApplied = false;

        if (Mathf.Abs(normal.x) > 0.5f || normal.y < -0.5f)
        {
            Vector2 bounceDirection = Vector2.Reflect(lastVelocity.normalized, normal);
            velocityAfterHit = bounceDirection * Mathf.Max(lastVelocity.magnitude, bounceForce);
            wallDamageApplied = DamageHit(1);
            if (wallDamageApplied)
                PlayDamageEffects(velocityAfterHit);
        }

    }

    private void PlayDamageEffects(Vector2 velocityAfterHit)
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

        TryPlayHitSound();
    }

    private bool TryApplyFallDamage(Collision2D collision)
    {
        if (Mathf.Abs(collision.relativeVelocity.y) < fallDamageVelocity)
            return false;

        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f)
            {
                return DamageHit(1);
            }
        }

        return false;
    }

    private void TryPlayHitSound()
    {
        if (Time.time < hitSoundCooldownUntil)
            return;

        if (audioSource != null && hitSound != null)
        {
            audioSource.PlayOneShot(hitSound);
            hitSoundCooldownUntil = Time.time + 0.1f;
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
using System.Collections;
using UnityEngine;

public class FlashEffect : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Coroutine flashRoutine;
    private Material originalMaterial;
    private Material flashMaterial;
    private MaterialPropertyBlock propertyBlock;
    private MaterialPropertyBlock originalPropertyBlock;

    public float flashDuration = 0.16f;
    public Color flashColor = Color.white;

    [SerializeField] private Shader flashShader;

    void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            //Debug.LogError("FlashEffect membutuhkan SpriteRenderer pada objek ini atau child-nya.", this);
            return;
        }

        if (flashShader == null)
            flashShader = Shader.Find("Sprites/HitFlash");

        if (flashShader == null)
        {
            //Debug.LogError("Shader Sprites/HitFlash tidak ditemukan.", this);
            return;
        }

        originalMaterial = spriteRenderer.sharedMaterial;
        flashMaterial = new Material(flashShader);
        spriteRenderer.sharedMaterial = flashMaterial;
        propertyBlock = new MaterialPropertyBlock();
        originalPropertyBlock = new MaterialPropertyBlock();
        spriteRenderer.GetPropertyBlock(originalPropertyBlock);
    }

    public void Flash()
    {
        if (spriteRenderer == null || flashMaterial == null || flashDuration <= 0f)
            return;

        StopFlash();
        flashRoutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        SetFlashAmount(1f);
        yield return new WaitForSecondsRealtime(flashDuration);
        SetFlashAmount(0f);
        flashRoutine = null;
    }

    private void SetFlashAmount(float amount)
    {
        spriteRenderer.GetPropertyBlock(propertyBlock);
        propertyBlock.SetColor("_FlashColor", flashColor);
        propertyBlock.SetFloat("_FlashAmount", amount);
        spriteRenderer.SetPropertyBlock(propertyBlock);
    }

    void OnDisable()
    {
        StopFlash();
        if (spriteRenderer != null && flashMaterial != null)
            SetFlashAmount(0f);
    }

    private void StopFlash()
    {
        if (flashRoutine == null)
            return;

        StopCoroutine(flashRoutine);
        flashRoutine = null;
    }

    void OnDestroy()
    {
        if (spriteRenderer != null && flashMaterial != null)
        {
            spriteRenderer.SetPropertyBlock(originalPropertyBlock);
            spriteRenderer.sharedMaterial = originalMaterial;
        }

        if (flashMaterial != null)
            Destroy(flashMaterial);
    }
}
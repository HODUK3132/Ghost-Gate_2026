using System.Collections;
using UnityEngine;

public class HitEffect : MonoBehaviour
{
    [Header("Hit Effect Settings")]
    public SpriteRenderer spriteRenderer;

    public Color hitColor = Color.red;

    public float flashDuration = 0.1f;

    private Color originalColor;
    private Coroutine flashCoroutine;

    private void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;
    }

    public void PlayHitEffect()
    {
        if (spriteRenderer == null) return;
        if (!isActiveAndEnabled) return;

        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        flashCoroutine = StartCoroutine(Flash());
    }

    private IEnumerator Flash()
    {
        spriteRenderer.color = hitColor;

        yield return new WaitForSecondsRealtime(flashDuration);

        spriteRenderer.color = originalColor;

        flashCoroutine = null;
    }

    private void OnDisable()
    {
        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
            flashCoroutine = null;
        }

        if (spriteRenderer != null)
            spriteRenderer.color = originalColor;
    }
}
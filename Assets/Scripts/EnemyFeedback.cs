using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;

public class EnemyFeedback : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip hitSound;
    public AudioClip deathSound;
    public float normalHitPitch = 1.0f;
    public float critHitPitch = 0.7f;
    public Color hitColor = Color.red;
    public float hitFlashDuration = 0.1f;
    public float punchDuration = 0.14f;
    public float punchScale = 0.92f;
    public float deathFadeDuration = 0.4f;

    private Image enemyImage;
    private RectTransform rectTransform;
    private Color originalColor;
    private Vector3 originalScale;
    private Coroutine hitCoroutine;

    private void Awake()
    {
        enemyImage = GetComponent<Image>();
        rectTransform = GetComponent<RectTransform>();

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;

        if (enemyImage != null)
        {
            originalColor = enemyImage.color;
        }

        if (rectTransform != null)
        {
            originalScale = rectTransform.localScale;
        }
    }

    public void PlayHitEffect(bool isCrit = false)
    {
        if (audioSource != null && hitSound != null)
        {
            audioSource.pitch = isCrit ? critHitPitch : normalHitPitch;
            audioSource.PlayOneShot(hitSound);
        }

        if (hitCoroutine != null)
        {
            StopCoroutine(hitCoroutine);
        }
        hitCoroutine = StartCoroutine(HitRoutine());
    }

    public void PlayDeathEffect(Action onDeathComplete)
    {
        if (audioSource != null && deathSound != null)
        {
            audioSource.pitch = 1.0f;
            audioSource.PlayOneShot(deathSound);
        }

        if (hitCoroutine != null)
        {
            StopCoroutine(hitCoroutine);
            hitCoroutine = null;
        }

        StartCoroutine(DeathRoutine(onDeathComplete));
    }

    private IEnumerator HitRoutine()
    {
        if (enemyImage != null)
        {
            enemyImage.color = hitColor;
        }

        Vector3 targetScale = originalScale * punchScale;
        float duration = Mathf.Max(hitFlashDuration, punchDuration);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            if (enemyImage != null && elapsed >= hitFlashDuration)
            {
                enemyImage.color = originalColor;
            }

            if (rectTransform != null)
            {
                if (elapsed < punchDuration)
                {
                    float t = elapsed / punchDuration;
                    float curve = Mathf.Sin(t * Mathf.PI);
                    rectTransform.localScale = Vector3.Lerp(originalScale, targetScale, curve);
                }
                else
                {
                    rectTransform.localScale = originalScale;
                }
            }

            yield return null;
        }

        if (enemyImage != null) enemyImage.color = originalColor;
        if (rectTransform != null) rectTransform.localScale = originalScale;
        hitCoroutine = null;
    }

    private IEnumerator DeathRoutine(Action onDeathComplete)
    {
        if (rectTransform != null) rectTransform.localScale = originalScale;

        float elapsed = 0f;
        Color startColor = hitColor;
        startColor.a = 1f;

        if (enemyImage != null)
        {
            enemyImage.color = startColor;
        }

        while (elapsed < deathFadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / deathFadeDuration);

            if (enemyImage != null)
            {
                Color c = Color.Lerp(startColor, originalColor, elapsed / deathFadeDuration);
                c.a = alpha;
                enemyImage.color = c;
            }

            yield return null;
        }

        if (enemyImage != null)
        {
            Color resetColor = originalColor;
            resetColor.a = 1f;
            enemyImage.color = resetColor;
        }

        onDeathComplete?.Invoke();
    }
}

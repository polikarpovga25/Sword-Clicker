using UnityEngine;
using System.Collections;

public class SwordVisual : MonoBehaviour
{
    public float swingAngle = -45f;
    public float swingDuration = 0.12f;

    private RectTransform rectTransform;
    private Quaternion originalRotation;
    private Coroutine swingCoroutine;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            originalRotation = rectTransform.localRotation;
        }
    }

    public void PlaySwing()
    {
        if (rectTransform == null) return;

        if (swingCoroutine != null)
        {
            StopCoroutine(swingCoroutine);
            rectTransform.localRotation = originalRotation;
        }

        swingCoroutine = StartCoroutine(SwingRoutine());
    }

    private IEnumerator SwingRoutine()
    {
        Quaternion targetRotation = originalRotation * Quaternion.Euler(0f, 0f, -swingAngle);
        float halfDuration = swingDuration * 0.5f;
        float elapsed = 0f;

        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;
            rectTransform.localRotation = Quaternion.Lerp(originalRotation, targetRotation, elapsed / halfDuration);
            yield return null;
        }

        elapsed = 0f;
        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;
            rectTransform.localRotation = Quaternion.Lerp(targetRotation, originalRotation, elapsed / halfDuration);
            yield return null;
        }

        rectTransform.localRotation = originalRotation;
        swingCoroutine = null;
    }
}
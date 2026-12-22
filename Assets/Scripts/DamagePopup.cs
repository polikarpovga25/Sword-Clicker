using UnityEngine;
using TMPro;

public class DamagePopup : MonoBehaviour
{
    public float moveSpeed = 80f;
    public float lifetime = 0.7f;

    private TextMeshProUGUI textMesh;
    private RectTransform rectTransform;
    private Color textColor;
    private float timer = 0f;

    private void Awake()
    {
        textMesh = GetComponent<TextMeshProUGUI>();
        rectTransform = GetComponent<RectTransform>();
    }

    public void Setup(int damageAmount, bool isCrit, Color normalColor, Color critColor)
    {
        if (textMesh == null) textMesh = GetComponent<TextMeshProUGUI>();

        textMesh.text = isCrit ? "-" + damageAmount + "!" : "-" + damageAmount;
        textColor = isCrit ? critColor : normalColor;
        textMesh.color = textColor;

        if (isCrit)
        {
            transform.localScale = Vector3.one * 1.35f;
        }
        else
        {
            transform.localScale = Vector3.one;
        }
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (rectTransform != null)
        {
            rectTransform.anchoredPosition += Vector2.up * moveSpeed * Time.deltaTime;
        }

        if (textMesh != null)
        {
            float alpha = Mathf.Lerp(1f, 0f, timer / lifetime);
            textColor.a = alpha;
            textMesh.color = textColor;
        }

        if (timer >= lifetime)
        {
            Destroy(gameObject);
        }
    }
}
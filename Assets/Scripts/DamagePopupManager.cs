using UnityEngine;

public class DamagePopupManager : MonoBehaviour
{
    public GameObject damagePopupPrefab;
    public RectTransform popupContainer;
    public Color normalDamageColor = Color.white;
    public Color critDamageColor = new Color(1f, 0.8f, 0.1f, 1f);
    public float randomOffsetRange = 40f;

    public void ShowDamage(int damage, bool isCrit)
    {
        if (damagePopupPrefab == null || popupContainer == null) return;

        GameObject popupObj = Instantiate(damagePopupPrefab, popupContainer);
        RectTransform rect = popupObj.GetComponent<RectTransform>();

        if (rect != null)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = UnityEngine.Random.insideUnitCircle * randomOffsetRange;
        }

        DamagePopup popup = popupObj.GetComponent<DamagePopup>();
        if (popup == null)
        {
            popup = popupObj.AddComponent<DamagePopup>();
        }

        popup.Setup(damage, isCrit, normalDamageColor, critDamageColor);
    }
}
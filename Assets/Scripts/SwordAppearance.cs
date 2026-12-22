using UnityEngine;
using UnityEngine.UI;

public class SwordAppearance : MonoBehaviour
{
    public Color defaultColor = Color.white;
    public Color maxPurpleColor = new Color(0.75f, 0.3f, 1f, 1f);
    public Color maxGlowColor = new Color(0.65f, 0.15f, 1f, 0.95f);
    public int maxSharpens = 8;

    private Image swordImage;
    private Outline swordOutline;
    private int currentSharpenCount = -1;

    private void Awake()
    {
        swordImage = GetComponent<Image>();
        swordOutline = GetComponent<Outline>();
        if (swordOutline == null)
        {
            swordOutline = gameObject.AddComponent<Outline>();
            swordOutline.effectDistance = new Vector2(4f, -4f);
        }
    }

    private void Update()
    {
        if (GameData.Instance == null || swordImage == null) return;

        int sharpens = GameData.Instance.SharpenCount;
        if (sharpens != currentSharpenCount)
        {
            currentSharpenCount = sharpens;
            ApplySharpenVisual(sharpens);
        }
    }

    private void ApplySharpenVisual(int sharpens)
    {
        float progress = Mathf.Clamp01((float)sharpens / maxSharpens);

        swordImage.color = Color.Lerp(defaultColor, maxPurpleColor, progress);

        if (swordOutline != null)
        {
            Color glow = maxGlowColor;
            glow.a = Mathf.Lerp(0f, maxGlowColor.a, progress);
            swordOutline.effectColor = glow;
        }
    }
}
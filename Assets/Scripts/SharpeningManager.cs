using UnityEngine;
using UnityEngine.UI;

public class SharpeningManager : MonoBehaviour
{
    public GameObject sharpeningPanel;
    public Button damageAspectButton;
    public Button critAspectButton;
    public Button speedAspectButton;
    public Enemy enemy;

    private int lastSharpenedLevel = 0;

    private void Start()
    {
        if (sharpeningPanel != null) sharpeningPanel.SetActive(false);

        if (damageAspectButton != null) damageAspectButton.onClick.AddListener(UpgradeDamageAspect);
        if (critAspectButton != null) critAspectButton.onClick.AddListener(UpgradeCritAspect);
        if (speedAspectButton != null) speedAspectButton.onClick.AddListener(UpgradeSpeedAspect);
    }

    private void Update()
    {
        if (GameData.Instance == null) return;

        int currentLevel = GameData.Instance.PlayerLevel;
        if (currentLevel > 0 && currentLevel % 5 == 0 && currentLevel != lastSharpenedLevel)
        {
            lastSharpenedLevel = currentLevel;
            OpenPanel();
        }
    }

    private void OpenPanel()
    {
        if (sharpeningPanel != null)
        {
            sharpeningPanel.SetActive(true);
        }
    }

    private void ClosePanel()
    {
        if (sharpeningPanel != null)
        {
            sharpeningPanel.SetActive(false);
        }
    }

    private void UpgradeDamageAspect()
    {
        GameData.Instance.SwordDamage += 3;
        GameData.Instance.SharpenCount++;
        ClosePanel();
    }

    private void UpgradeCritAspect()
    {
        GameData.Instance.CritMultiplier += 0.5f;
        GameData.Instance.SharpenCount++;
        ClosePanel();
    }

    private void UpgradeSpeedAspect()
    {
        if (enemy != null)
        {
            enemy.ReduceCooldown(0.05f);
        }
        GameData.Instance.SharpenCount++;
        ClosePanel();
    }
}
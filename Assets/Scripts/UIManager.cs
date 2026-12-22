using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI damageText;
    public TextMeshProUGUI upgradeCostText;
    public TextMeshProUGUI enemyHealthText;
    public Slider enemyHealthBar;
    
    public Enemy enemy;
    public UpgradeManager upgradeManager;
    public Button upgradeButton;

    private void Start()
    {
        if (upgradeButton != null) upgradeButton.onClick.AddListener(OnUpgradeClicked);
    }

    private void Update()
    {
        if (GameData.Instance != null)
        {
            goldText.text = "Золото: " + GameData.Instance.Gold;
            levelText.text = "Уровень: " + GameData.Instance.PlayerLevel;
            damageText.text = "Урон: " + GameData.Instance.SwordDamage;
            upgradeCostText.text = "Цена улучшения: " + GameData.Instance.UpgradeCost;
        }

        if (enemy != null)
        {
            int currentHp = enemy.GetCurrentHealth();
            int maxHp = enemy.GetMaxHealth();

            if (enemyHealthText != null)
            {
                enemyHealthText.text = currentHp + " / " + maxHp;
            }

            if (enemyHealthBar != null)
            {
                enemyHealthBar.maxValue = maxHp;
                enemyHealthBar.value = currentHp;
            }
        }
    }

    private void OnUpgradeClicked()
    {
        upgradeManager.TryUpgradeDamage();
    }
}
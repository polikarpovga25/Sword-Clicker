using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI damageText;
    public TextMeshProUGUI upgradeCostText;
    public TextMeshProUGUI passiveDamageText;
    public TextMeshProUGUI passiveUpgradeCostText;
    public TextMeshProUGUI enemyHealthText;
    public TextMeshProUGUI experienceText;
    public Slider enemyHealthBar;
    public Slider experienceBar;
    
    public Enemy enemy;
    public UpgradeManager upgradeManager;
    public Button upgradeButton;
    public Button passiveUpgradeButton;

    private void Start()
    {
        if (upgradeButton != null) upgradeButton.onClick.AddListener(OnUpgradeClicked);
        if (passiveUpgradeButton != null) passiveUpgradeButton.onClick.AddListener(OnPassiveUpgradeClicked);
    }

    private void Update()
    {
        if (GameData.Instance != null)
        {
            goldText.text = "Золото: " + GameData.Instance.Gold;
            if (levelText != null) levelText.text = "Уровень: " + GameData.Instance.PlayerLevel;
            damageText.text = "Урон: " + GameData.Instance.SwordDamage;
            upgradeCostText.text = "Цена улучшения: " + GameData.Instance.UpgradeCost;

            if (passiveDamageText != null)
            {
                passiveDamageText.text = "Пассивный урон: " + GameData.Instance.PassiveDamage + " / сек.";
            }

            if (passiveUpgradeCostText != null)
            {
                passiveUpgradeCostText.text = "Цена улучшения: " + GameData.Instance.PassiveUpgradeCost;
            }

            int currentExp = GameData.Instance.Experience;
            int requiredExp = GameData.Instance.PlayerLevel * 10;

            if (experienceText != null)
            {
                experienceText.text = "LVL: " + GameData.Instance.PlayerLevel + " (" + currentExp + "/" + requiredExp + ")";
            }

            if (experienceBar != null)
            {
                experienceBar.maxValue = requiredExp;
                experienceBar.value = currentExp;
            }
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

    private void OnPassiveUpgradeClicked()
    {
        upgradeManager.TryUpgradePassiveDamage();
    }
}

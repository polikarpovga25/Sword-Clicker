using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    public bool TryUpgradeDamage()
    {
        if (GameData.Instance.Gold >= GameData.Instance.UpgradeCost)
        {
            GameData.Instance.Gold -= GameData.Instance.UpgradeCost;
            GameData.Instance.SwordDamage += 1;
            GameData.Instance.UpgradeCost = Mathf.RoundToInt(GameData.Instance.UpgradeCost * 1.5f);
            return true;
        }
        return false;
    }

    public bool TryUpgradePassiveDamage()
    {
        if (GameData.Instance.Gold >= GameData.Instance.PassiveUpgradeCost)
        {
            GameData.Instance.Gold -= GameData.Instance.PassiveUpgradeCost;
            GameData.Instance.PassiveDamage += 1;
            GameData.Instance.PassiveUpgradeCost = Mathf.RoundToInt(GameData.Instance.PassiveUpgradeCost * 1.5f);
            return true;
        }
        return false;
    }
}
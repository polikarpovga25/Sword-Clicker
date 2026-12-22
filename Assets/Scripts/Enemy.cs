using UnityEngine;
using UnityEngine.EventSystems;
using System;

public class Enemy : MonoBehaviour, IPointerDownHandler
{
    public event Action OnEnemyDefeated;

    public GameObject weakPointPrefab;
    public RectTransform weakPointContainer;
    public SwordVisual swordVisual;
    public EnemyFeedback enemyFeedback;
    public DamagePopupManager damagePopupManager;
    public float attackCooldown = 0.5f;
    public float weakPointRadius = 60f;
    public float baseSize = 400f;
    public float sizePerLevel = 10f;
    public float maxSize = 600f;
    public float healthScalingMultiplier = 1.35f;

    public int maxHealth = 10;
    private int currentHealth;
    private GameObject activeWeakPoint;
    private float nextAttackTime = 0f;
    private bool isDying = false;

    private void Start()
    {
        if (enemyFeedback == null)
        {
            enemyFeedback = GetComponent<EnemyFeedback>();
        }

        if (weakPointContainer == null)
        {
            weakPointContainer = GetComponent<RectTransform>();
        }

        ResetEnemy();

        if (weakPointPrefab != null && weakPointContainer != null)
        {
            activeWeakPoint = Instantiate(weakPointPrefab, weakPointContainer);

            WeakPoint wp = activeWeakPoint.GetComponent<WeakPoint>();
            if (wp == null)
            {
                wp = activeWeakPoint.AddComponent<WeakPoint>();
            }

            wp.Initialize(this);
            activeWeakPoint.SetActive(false);
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (isDying || Time.time < nextAttackTime) return;
        nextAttackTime = Time.time + attackCooldown;

        if (swordVisual != null) swordVisual.PlaySwing();

        int dmg = GameData.Instance.SwordDamage;
        if (damagePopupManager != null) damagePopupManager.ShowDamage(dmg, false);
        TakeDamage(dmg, false);

        if (!isDying && activeWeakPoint != null && !activeWeakPoint.activeSelf)
        {
            SpawnWeakPoint();
        }
    }

    public void TakeDamage(int damage, bool isCrit = false)
    {
        if (isDying) return;

        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
        else
        {
            if (enemyFeedback != null) enemyFeedback.PlayHitEffect(isCrit);
        }
    }

    public void TakeCritDamage()
    {
        if (isDying || Time.time < nextAttackTime) return;
        nextAttackTime = Time.time + attackCooldown;

        if (swordVisual != null) swordVisual.PlaySwing();

        int critDamage = Mathf.CeilToInt(GameData.Instance.SwordDamage * GameData.Instance.CritMultiplier);
        if (damagePopupManager != null) damagePopupManager.ShowDamage(critDamage, true);
        TakeDamage(critDamage, true);

        if (!isDying && currentHealth > 0)
        {
            SpawnWeakPoint();
        }
    }

    public void ReduceCooldown(float amount)
    {
        attackCooldown = Mathf.Max(0.1f, attackCooldown - amount);
    }

    private void Die()
    {
        isDying = true;
        if (activeWeakPoint != null) activeWeakPoint.SetActive(false);

        if (enemyFeedback != null)
        {
            enemyFeedback.PlayDeathEffect(FinishDeath);
        }
        else
        {
            FinishDeath();
        }
    }

    private void FinishDeath()
    {
        OnEnemyDefeated?.Invoke();
        ResetEnemy();
        isDying = false;
    }

    private void ResetEnemy()
    {
        int level = 1;
        if (GameData.Instance != null)
        {
            level = GameData.Instance.PlayerLevel;
            maxHealth = Mathf.RoundToInt((10 + (level - 1) * 5) * Mathf.Pow(healthScalingMultiplier, level - 1));
        }
        else
        {
            maxHealth = 10;
        }
        currentHealth = maxHealth;

        RectTransform rectTransform = GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            float currentSize = Mathf.Min(maxSize, baseSize + (level - 1) * sizePerLevel);
            rectTransform.sizeDelta = new Vector2(currentSize, currentSize);
        }
    }

    private void SpawnWeakPoint()
    {
        if (activeWeakPoint == null) return;

        Vector2 randomOffset = UnityEngine.Random.insideUnitCircle * weakPointRadius;

        RectTransform wpRect = activeWeakPoint.GetComponent<RectTransform>();
        wpRect.anchorMin = new Vector2(0.5f, 0.5f);
        wpRect.anchorMax = new Vector2(0.5f, 0.5f);
        wpRect.pivot = new Vector2(0.5f, 0.5f);
        wpRect.anchoredPosition = randomOffset;
        activeWeakPoint.SetActive(true);
    }

    public int GetCurrentHealth() => currentHealth;
    public int GetMaxHealth() => maxHealth;
}

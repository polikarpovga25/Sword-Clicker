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
    public float attackCooldown = 0.5f;
    public float weakPointRadius = 60f;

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
        TakeDamage(GameData.Instance.SwordDamage);

        if (!isDying && activeWeakPoint != null && !activeWeakPoint.activeSelf)
        {
            SpawnWeakPoint();
        }
    }

    public void TakeDamage(int damage)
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
            if (enemyFeedback != null) enemyFeedback.PlayHitEffect();
        }
    }

    public void TakeCritDamage()
    {
        if (isDying || Time.time < nextAttackTime) return;
        nextAttackTime = Time.time + attackCooldown;

        if (swordVisual != null) swordVisual.PlaySwing();
        int critDamage = Mathf.RoundToInt(GameData.Instance.SwordDamage * GameData.Instance.CritMultiplier);
        TakeDamage(critDamage);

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
        if (GameData.Instance != null)
        {
            maxHealth = Mathf.RoundToInt(10 * Mathf.Pow(1.15f, GameData.Instance.PlayerLevel - 1));
        }
        else
        {
            maxHealth = 10;
        }
        currentHealth = maxHealth;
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

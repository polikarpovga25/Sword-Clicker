using UnityEngine;

public class PassiveDamageManager : MonoBehaviour
{
    public Enemy enemy;
    public float tickInterval = 1.0f;

    private float timer = 0f;

    private void Update()
    {
        if (GameData.Instance == null || enemy == null) return;
        if (GameData.Instance.PassiveDamage <= 0) return;

        timer += Time.deltaTime;
        if (timer >= tickInterval)
        {
            timer -= tickInterval;
            enemy.TakeDamage(GameData.Instance.PassiveDamage);
        }
    }
}
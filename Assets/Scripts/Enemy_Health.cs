using UnityEngine;

public class Enemy_Health : MonoBehaviour
{
    public int expReward = 3;
    public delegate void MonsterDefeated(int exp);
    public static event MonsterDefeated OnMonsterDefeated;
    public static event System.Action<GameObject> OnEnemyKilled;

    public int maxHealth;
    public int currentHealth;

    public void Start()
    {
        currentHealth = maxHealth;
    }

    public void ChangeHealth(int amount)
    {
        currentHealth += amount;

        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
        else if (currentHealth <= 0)
        {
            OnMonsterDefeated?.Invoke(expReward);
            OnEnemyKilled?.Invoke(gameObject);
            Destroy(gameObject);
        }
    }
}


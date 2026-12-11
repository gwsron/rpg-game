using UnityEngine;

public class EnemyCounter : MonoBehaviour
{
    [Header("Quest Link")]
    public QuestManager questManager;

    private int currentKills;

    private void OnEnable()
    {
        Enemy_Health.OnEnemyKilled += HandleEnemyKilled;
    }

    private void OnDisable()
    {
        Enemy_Health.OnEnemyKilled -= HandleEnemyKilled;
    }

    private void HandleEnemyKilled(GameObject enemy)
    {
        if (questManager == null || !questManager.IsQuestActive())
            return;

        currentKills++;
        questManager.OnEnemyKillCountChanged(currentKills);
    }

    public void ResetCounter()
    {
        currentKills = 0;
    }
}

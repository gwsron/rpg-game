using UnityEngine;
using TMPro;

public class QuestManager : MonoBehaviour
{
     public static QuestManager Instance;
     public GameObject questCompleteText;
    [Header("Quest Settings")]
    public int requiredKills = 3;
    public int rewardXp = 10;
    public GameObject enemyGroup;
    public ExpManager expManager;
    public EnemyCounter enemyCounter;

    [Header("UI")]
    public TMP_Text questStatusText;
    public TMP_Text questProgressText;

    private int currentKills;
    private bool questActive;
    private bool questComplete;

    private void Start()
    {
        if (enemyGroup != null)
        {
            enemyGroup.SetActive(false);
        }

        if (enemyCounter != null)
        {
            enemyCounter.questManager = this;
            enemyCounter.ResetCounter();
        }

        UpdateUI();
    }

    public void StartQuest()
    {
        if (questActive || questComplete)
            return;

        questActive = true;
        currentKills = 0;

        if (enemyCounter != null)
        {
            enemyCounter.ResetCounter();
        }

        if (enemyGroup != null)
        {
            enemyGroup.SetActive(true);
        }

        UpdateUI();
    }
    private void Awake()
{
    Instance = this;
}

    public bool IsQuestStarted()
    {
        return questActive || questComplete;
    }

    public bool IsQuestActive()
    {
        return questActive;
    }

    public void OnEnemyKillCountChanged(int killCount)
    {
        currentKills = killCount;
        UpdateUI();

        if (currentKills >= requiredKills && !questComplete)
        {
            CompleteQuest();
        }
    }
private void CompleteQuest()
{
    questComplete = true;
    questActive = false;

    if (questCompleteText != null)
    {
        questCompleteText.SetActive(true);
    }

    if (expManager == null)
    {
        expManager = FindObjectOfType<ExpManager>();
    }

    if (expManager != null)
    {
        expManager.GainExperience(rewardXp);
    }

    UpdateUI();
}

    private void UpdateUI()
    {
        if (questStatusText != null)
        {
            if (questComplete)
            {
                questStatusText.text = "QUEST COMPLETE";
            }
            else if (questActive)
            {
                questStatusText.text = "Quest active: defeat enemies";
            }
            else
            {
                questStatusText.text = "Talk to the villager to start quest";
            }
        }

        if (questProgressText != null)
        {
            if (questActive)
            {
                questProgressText.text = $"Kills: {currentKills}/{requiredKills}";
            }
            else if (questComplete)
            {
                questProgressText.text = $"Reward: +{rewardXp} XP";
            }
            else
            {
                questProgressText.text = string.Empty;
            }
        }
    }
}

using UnityEngine;
using TMPro;

public class VillagerQuest : MonoBehaviour
{
    [Header("Enemy Setup")]
    public GameObject enemiesGroup;
    public GameObject[] enemies;

    [Header("UI")]
    public GameObject questCompleteText;
    public TMP_Text interactHintText;
    public GameObject dialogPanel;
    public TMP_Text dialogText;

    [Header("Quest Dialog")]
    public string questDialog = "Please defeat 3 enemies!";
    public string interactHint = "Press E to talk";
    public string acceptHint = "Press E to accept quest";

    private bool playerInRange;
    private bool dialogVisible;
    private bool questStarted;
    private bool questCompleted;

    private void Start()
    {
        // Hide UI at start
        if (interactHintText != null)
        {
            interactHintText.gameObject.SetActive(false);
        }

        if (dialogPanel != null)
        {
            dialogPanel.SetActive(false);
        }

        if (questCompleteText != null)
        {
            questCompleteText.SetActive(false);
        }

        // Hide enemies at start
        if (enemiesGroup != null)
        {
            enemiesGroup.SetActive(false);
        }
    }

    private void Update()
    {
        // Quest complete check
        if (questStarted && !questCompleted)
        {
            bool allDead = true;

            foreach (GameObject enemy in enemies)
            {
                if (enemy != null)
                {
                    allDead = false;
                    break;
                }
            }

            if (allDead)
            {
                questCompleted = true;

                if (questCompleteText != null)
                {
                    questCompleteText.SetActive(true);
                }
            }
        }

        // Interaction
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            if (!questStarted)
            {
                if (!dialogVisible)
                {
                    ShowDialog();
                }
                else
                {
                    AcceptQuest();
                }
            }
        }
    }

    private void ShowDialog()
    {
        dialogVisible = true;

        if (dialogPanel != null)
        {
            dialogPanel.SetActive(true);
        }

        if (dialogText != null)
        {
            dialogText.text = questDialog + "\n\nPress E to accept.";
        }

        if (interactHintText != null)
        {
            interactHintText.text = acceptHint;
        }
    }

    private void AcceptQuest()
    {
        questStarted = true;
        dialogVisible = false;

        // Hide dialogue
        if (dialogPanel != null)
        {
            dialogPanel.SetActive(false);
        }

        // Spawn enemies
        if (enemiesGroup != null)
        {
            enemiesGroup.SetActive(true);
        }

        // Hide villager visually
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.enabled = false;
        }

        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = false;
        }

        if (interactHintText != null)
        {
            interactHintText.gameObject.SetActive(false);
        }
    }

    private void UpdateHintText()
    {
        if (interactHintText == null)
            return;

        if (playerInRange && !questStarted)
        {
            interactHintText.gameObject.SetActive(true);
            interactHintText.text = interactHint;
        }
        else
        {
            interactHintText.gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            UpdateHintText();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            dialogVisible = false;

            if (interactHintText != null)
            {
                interactHintText.gameObject.SetActive(false);
            }

            if (dialogPanel != null)
            {
                dialogPanel.SetActive(false);
            }
        }
    }
}
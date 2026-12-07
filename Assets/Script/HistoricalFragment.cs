
using UnityEngine;
using UnityEngine.InputSystem;

public class HistoricalFragment : MonoBehaviour
{
    [Header("Historical Record")]
    public string historicalDate;

    [TextArea(5, 12)]
    public string content;

    [Header("UI")]
    [SerializeField] private HistoryUI historyUI;
    [SerializeField] private PromptFade promptFade;

    [Header("NPC Response")]
    [SerializeField] private DialogueManager dialogueManager;
    [SerializeField] private DialogueData responseDialogue;
    [SerializeField] private GameObject npc;

    [Header("Objective")]
    [SerializeField] private ObjectiveManager objectiveManager;

    private bool playerInRange;
    private bool consumed;

    private void Update()
    {
        bool canShowPrompt =
            playerInRange &&
            !consumed &&
            historyUI != null &&
            historyUI.CanOpen &&
            !historyUI.IsOpen;

        if (promptFade != null)
        {
            if (canShowPrompt)
                promptFade.Show();
            else
                promptFade.Hide();
        }

        if (!canShowPrompt)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            historyUI.ShowHistory(this);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerInRange = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerInRange = false;
    }

    public void OnReadComplete()
    {
        if (consumed)
            return;

        consumed = true;

        if (promptFade != null)
            promptFade.Hide();

        // Update objective progress
        if (objectiveManager != null)
            objectiveManager.RegisterRemnantRead();

        // Remove note from scene
        gameObject.SetActive(false);
        Destroy(gameObject);

        // Start NPC response
        if (dialogueManager != null && responseDialogue != null)
        {
            Debug.Log($"Dialog terpanggil");
            dialogueManager.StartDialogue(
                responseDialogue,
                npc
            );
        }
    }
}

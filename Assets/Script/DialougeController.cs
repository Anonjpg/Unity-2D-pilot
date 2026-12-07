
using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    [Header("Dialogue")]
    [SerializeField] private DialogueManager dialogueManager;
    [SerializeField] private DialogueData dialogueData;

    [Header("NPC (Optional)")]
    [SerializeField] private GameObject npc;

    private bool hasTriggered;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasTriggered)
            return;

        if (other.CompareTag("Player"))
        {
            if (dialogueManager == null || dialogueData == null)
            {
                Debug.LogWarning(
                    "DialogueManager atau DialogueData belum diatur!"
                );
                return;
            }

            hasTriggered = true;

            dialogueManager.StartDialogue(
                dialogueData,
                npc
            );
        }
    }
}

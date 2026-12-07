
using UnityEngine;
using UnityEngine.SceneManagement;

public class ObjectiveCompletionTrigger : MonoBehaviour
{
    [Header("Dialogue")]
    [SerializeField] private DialogueData dialogueData;
    [SerializeField] private GameObject npc;

    [Header("Scene Transition")]
    [SerializeField] private string nextSceneName;
    [SerializeField] private SceneTransition sceneTransition;

    private DialogueManager dialogueManager;
    private bool hasTriggered;

    public void Initialize(DialogueManager manager, GameObject npcReference)
    {
        dialogueManager = manager;

        if (npcReference != null)
            npc = npcReference;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasTriggered || !other.CompareTag("Player"))
            return;

        if (dialogueManager == null || dialogueData == null)
        {
            Debug.LogWarning("DialogueManager atau DialogueData belum diatur!");
            return;
        }

        if (string.IsNullOrEmpty(nextSceneName))
        {
            Debug.LogWarning("Nama scene tujuan belum diatur!");
            return;
        }

        hasTriggered = true;

        // Prevent the trigger from activating again
        GetComponent<Collider2D>().enabled = false;

        dialogueManager.StartDialogue(
        dialogueData,
        npc,
        () => sceneTransition.GoToLoadingScene());
    }
}

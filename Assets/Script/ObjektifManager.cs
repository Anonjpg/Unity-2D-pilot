
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class ObjectiveManager : MonoBehaviour
{
    [Header("Objective Panel")]
    [SerializeField] private GameObject objectivePanel;

    [Header("Remnants Objective")]
    [SerializeField] private TMP_Text remnantsText;
    [SerializeField] private GameObject remnantsCheckmark;
    [SerializeField] private int requiredRemnants = 3;

    [Header("Checkpoint Objective")]
    [SerializeField] private TMP_Text checkpointText;
    [SerializeField] private GameObject checkpointCheckmark;

    [Header("Completion Trigger")]
    [SerializeField] private GameObject completionTriggerPrefab;
    [SerializeField] private Transform triggerSpawnPoint;
    [SerializeField] private DialogueManager dialogueManager;
    [SerializeField] private GameObject completionNPC;

private bool completionTriggerSpawned;

    private int collectedRemnants;
    private bool checkpointCompleted;

    private void Start()
    {
        collectedRemnants = 0;
        checkpointCompleted = false;

        // Hide objective UI when the game starts
        objectivePanel.SetActive(false);

        UpdateRemnantsUI();
        UpdateCheckpointUI();
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.jKey.wasPressedThisFrame)
        {
            ToggleObjectivePanel();
        }
    }

    private void ToggleObjectivePanel()
    {
        if (objectivePanel == null)
            return;

        objectivePanel.SetActive(!objectivePanel.activeSelf);
    }

    public void RegisterRemnantRead()
    {
        if (collectedRemnants >= requiredRemnants)
            return;

        collectedRemnants++;

        UpdateRemnantsUI();

        if (collectedRemnants >= requiredRemnants)
        {
            SpawnCompletionTrigger();
        }
    }

    public void CompleteCheckpoint()
    {
        if (checkpointCompleted)
            return;

        checkpointCompleted = true;

        UpdateCheckpointUI();
    }

    private void UpdateRemnantsUI()
    {
        if (remnantsText != null)
        {
            remnantsText.text =
                $"Read the Remnants {collectedRemnants}/{requiredRemnants}";
        }

        if (remnantsCheckmark != null)
        {
            remnantsCheckmark.SetActive(
                collectedRemnants >= requiredRemnants
            );
        }
    }

    private void UpdateCheckpointUI()
    {
        if (checkpointCheckmark != null)
            checkpointCheckmark.SetActive(checkpointCompleted);
    }

    public bool AreRemnantsCompleted()
    {
        return collectedRemnants >= requiredRemnants;
    }

    public ObjectiveSaveData CaptureProgress()
    {
        return new ObjectiveSaveData
        {
            collectedRemnants = collectedRemnants,
            checkpointCompleted = checkpointCompleted
        };
    }

    public void RestoreProgress(ObjectiveSaveData progress)
    {
        if (progress == null)
            return;

        collectedRemnants = Mathf.Clamp(progress.collectedRemnants, 0, Mathf.Max(0, requiredRemnants));
        checkpointCompleted = progress.checkpointCompleted;

        UpdateRemnantsUI();
        UpdateCheckpointUI();

        if (AreRemnantsCompleted())
            SpawnCompletionTrigger();
    }

    private void SpawnCompletionTrigger()
    {
        if (completionTriggerSpawned)
            return;

        if (completionTriggerPrefab == null ||
            triggerSpawnPoint == null)
        {
            Debug.LogWarning("Completion Trigger belum dikonfigurasi!");
            return;
        }

        GameObject triggerObject = Instantiate(
            completionTriggerPrefab,
            triggerSpawnPoint.position,
            triggerSpawnPoint.rotation
        );

        ObjectiveCompletionTrigger trigger =
            triggerObject.GetComponent<ObjectiveCompletionTrigger>();

        if (trigger == null)
        {
            Debug.LogError("Prefab tidak memiliki ObjectiveCompletionTrigger!");
            Destroy(triggerObject);
            return;
        }

        trigger.Initialize(dialogueManager, completionNPC);

        completionTriggerSpawned = true;

        Debug.Log("Semua catatan selesai! Completion Trigger telah muncul.");
    }
}

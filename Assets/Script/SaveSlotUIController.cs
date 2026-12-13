using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SaveSlotUIController : MonoBehaviour
{
    private const int SlotCount = 3;
    private const string DefaultValidationMessage = "Do you want to save here?";

    [Header("Slot selection")]
    [SerializeField] private Outline[] slotOutlines = new Outline[SlotCount];
    [SerializeField] private TMP_Text[] slotStatusLabels = new TMP_Text[SlotCount];

    [Header("Confirmation")]
    [SerializeField] private GameObject saveValidation;
    [SerializeField] private Graphic modalBackdrop;
    [SerializeField] private TMP_Text validationMessage;
    [SerializeField] private Button yesButton;
    [SerializeField] private Button backButton;

    [Header("Completion")]
    [SerializeField] private GameObject completePanel;
    [SerializeField] private TMP_Text completeMessage;
    [SerializeField] private Button completeBackButton;

    private int selectedSlot;
    private bool updateExistingSlot;

    private void Awake()
    {
        if (saveValidation != null)
            saveValidation.SetActive(false);

        if (completePanel != null)
        {
            completePanel.SetActive(false);
            if (completeMessage == null)
                completeMessage = completePanel.GetComponentInChildren<TMP_Text>(true);
        }

        SetModalBackdropRaycasts(false);
        SetSelectedOutline(0);
    }

    private void OnEnable()
    {
        if (yesButton != null)
            yesButton.onClick.AddListener(ConfirmSave);

        if (backButton != null)
            backButton.onClick.AddListener(CloseValidation);

        if (completeBackButton != null)
            completeBackButton.onClick.AddListener(CloseComplete);

        if (SaveController.Instance != null)
            SaveController.Instance.SlotsChanged += RefreshSlotStatus;

        SetModalBackdropRaycasts(IsModalOpen());
        RefreshSlotStatus();
    }

    private void OnDisable()
    {
        if (yesButton != null)
            yesButton.onClick.RemoveListener(ConfirmSave);

        if (backButton != null)
            backButton.onClick.RemoveListener(CloseValidation);

        if (completeBackButton != null)
            completeBackButton.onClick.RemoveListener(CloseComplete);

        if (SaveController.Instance != null)
            SaveController.Instance.SlotsChanged -= RefreshSlotStatus;
    }

    public void HandleSlotClick(int slotNumber, int clickCount)
    {
        if (slotNumber < 1 || slotNumber > SlotCount)
            return;

        selectedSlot = slotNumber;
        SetSelectedOutline(slotNumber);

        if (clickCount >= 2)
            OpenValidation(slotNumber);
    }

    private void OpenValidation(int slotNumber)
    {
        if (saveValidation == null)
        {
            Debug.LogError("SaveValidation belum dihubungkan pada SaveSlotUIController.");
            return;
        }

        if (completePanel != null)
            completePanel.SetActive(false);

        updateExistingSlot = SaveController.Instance != null && SaveController.Instance.HasSave(slotNumber);
        if (validationMessage != null)
        {
            validationMessage.text = updateExistingSlot
                ? "Update the save in this slot?"
                : DefaultValidationMessage;
        }

        if (yesButton != null)
            yesButton.interactable = true;

        saveValidation.SetActive(true);
        SetModalBackdropRaycasts(true);
    }

    private void ConfirmSave()
    {
        if (selectedSlot < 1 || selectedSlot > SlotCount || SaveController.Instance == null)
        {
            Debug.LogError("SaveController atau slot yang dipilih tidak tersedia.");
            return;
        }

        bool saveSucceeded;
        if (updateExistingSlot)
        {
            saveSucceeded = SaveController.Instance.TryUpdate(selectedSlot);
        }
        else
        {
            // Recheck in case the slot was filled after its confirmation opened.
            if (SaveController.Instance.HasSave(selectedSlot))
            {
                updateExistingSlot = true;
                if (validationMessage != null)
                    validationMessage.text = "Update the save in this slot?";
                return;
            }

            SaveController.Instance.Create(selectedSlot);
            saveSucceeded = SaveController.Instance.HasSave(selectedSlot);
        }

        if (!saveSucceeded)
        {
            if (validationMessage != null)
                validationMessage.text = updateExistingSlot
                    ? "Update failed. Please try again."
                    : "Save failed. Please try again.";
            return;
        }

        if (saveValidation != null)
            saveValidation.SetActive(false);

        if (completePanel != null)
            completePanel.SetActive(true);

        if (completeMessage != null)
            completeMessage.text = updateExistingSlot ? "Save Updated" : "Save Complete";

        SetModalBackdropRaycasts(true);
        RefreshSlotStatus();
    }

    private void CloseValidation()
    {
        if (saveValidation != null)
            saveValidation.SetActive(false);

        SetModalBackdropRaycasts(IsModalOpen());
    }

    private void CloseComplete()
    {
        if (completePanel != null)
            completePanel.SetActive(false);

        SetModalBackdropRaycasts(IsModalOpen());
    }

    private bool IsModalOpen()
    {
        return (saveValidation != null && saveValidation.activeSelf) ||
               (completePanel != null && completePanel.activeSelf);
    }

    private void SetModalBackdropRaycasts(bool blocksRaycasts)
    {
        if (modalBackdrop != null)
            modalBackdrop.raycastTarget = blocksRaycasts;
    }

    private void SetSelectedOutline(int slotNumber)
    {
        if (slotOutlines == null)
            return;

        for (int i = 0; i < slotOutlines.Length; i++)
        {
            Outline outline = slotOutlines[i];
            if (outline == null)
                continue;

            outline.effectDistance = new Vector2(6f, -6f);
            outline.enabled = slotNumber == i + 1;
        }
    }

    private void RefreshSlotStatus()
    {
        for (int i = 0; i < SlotCount; i++)
        {
            if (slotStatusLabels == null || i >= slotStatusLabels.Length || slotStatusLabels[i] == null)
                continue;

            bool occupied = SaveController.Instance != null && SaveController.Instance.HasSave(i + 1);
            slotStatusLabels[i].text = occupied ? "OCCUPIED" : "EMPTY";
        }
    }
}

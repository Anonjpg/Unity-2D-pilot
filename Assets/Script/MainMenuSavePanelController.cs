using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Connects the existing Main Menu save UI to SaveController.</summary>
public class MainMenuSavePanelController : MonoBehaviour
{
    private const int SlotCount = 3;

    [Header("Pages")]
    [SerializeField] private GameObject mainMenuPage;
    [SerializeField] private GameObject savePanelPage;

    [Header("Existing controls")]
    [SerializeField] private Button continueButton;
    [SerializeField] private GameObject backButtonObject;
    [SerializeField] private GameObject deleteButtonObject;
    [SerializeField] private GameObject[] saveSlotObjects = new GameObject[SlotCount];

    [Header("Existing slot labels")]
    [SerializeField] private TMP_Text[] slotStatusLabels = new TMP_Text[SlotCount];
    [SerializeField] private TMP_Text[] slotSceneLabels = new TMP_Text[SlotCount];
    [SerializeField] private TMP_Text[] slotDateLabels = new TMP_Text[SlotCount];

    [Header("Existing confirmation and completion UI")]
    [SerializeField] private GameObject deleteConfirmation;
    [SerializeField] private TMP_Text confirmationMessage;
    [SerializeField] private Button confirmDeleteButton;
    [SerializeField] private Button cancelDeleteButton;
    [SerializeField] private GameObject deleteCompletePanel;
    [SerializeField] private TMP_Text deleteCompleteMessage;
    [SerializeField] private Button deleteCompleteBackButton;

    private int selectedSlot;
    private bool deletePending;
    private Outline[] slotOutlines;
    private Button[] saveSlotButtons;
    private UnityEngine.Events.UnityAction[] slotActions;
    private int lastClickedSlot;
    private float lastSlotClickTime;

    private void Awake()
    {
        slotOutlines = new Outline[SlotCount];
        saveSlotButtons = new Button[SlotCount];
        slotActions = new UnityEngine.Events.UnityAction[SlotCount];
        for (int i = 0; i < SlotCount; i++)
        {
            if (saveSlotObjects != null && i < saveSlotObjects.Length && saveSlotObjects[i] != null)
            {
                GameObject slotObject = saveSlotObjects[i];
                saveSlotButtons[i] = slotObject.GetComponent<Button>();
                if (saveSlotButtons[i] == null)
                    saveSlotButtons[i] = slotObject.AddComponent<Button>();
                int slotNumber = i + 1;
                slotActions[i] = () => HandleSlotClick(slotNumber);
                saveSlotButtons[i].onClick.AddListener(slotActions[i]);
                Graphic graphic = slotObject.GetComponent<Graphic>();
                if (graphic == null)
                    graphic = slotObject.GetComponentInChildren<Graphic>();
                saveSlotButtons[i].targetGraphic = graphic;
                slotOutlines[i] = saveSlotButtons[i].GetComponent<Outline>();
                if (slotOutlines[i] == null)
                    slotOutlines[i] = saveSlotButtons[i].gameObject.AddComponent<Outline>();
                slotOutlines[i].effectDistance = new Vector2(5f, -5f);
                slotOutlines[i].enabled = false;
            }
        }

        SetButton(backButtonObject, GoBack);
        SetButton(deleteButtonObject, RequestDelete);
        if (confirmDeleteButton != null)
            confirmDeleteButton.onClick.AddListener(ConfirmDelete);
        if (cancelDeleteButton != null)
            cancelDeleteButton.onClick.AddListener(CancelDelete);
        if (deleteCompleteBackButton != null)
            deleteCompleteBackButton.onClick.AddListener(CloseDeleteComplete);

        SetPage(mainMenuPage, true);
        SetPage(savePanelPage, false);
        if (deleteConfirmation != null)
            deleteConfirmation.SetActive(false);
        if (deleteCompletePanel != null)
            deleteCompletePanel.SetActive(false);
    }

    private void OnEnable()
    {
        if (SaveController.Instance != null)
            SaveController.Instance.SlotsChanged += RefreshSlots;
        RefreshSlots();
    }

    private void OnDisable()
    {
        if (SaveController.Instance != null)
            SaveController.Instance.SlotsChanged -= RefreshSlots;
    }

    private void OnDestroy()
    {
        if (backButtonObject != null)
            RemoveButtonListener(backButtonObject, GoBack);
        if (deleteButtonObject != null)
            RemoveButtonListener(deleteButtonObject, RequestDelete);
        if (confirmDeleteButton != null)
            confirmDeleteButton.onClick.RemoveListener(ConfirmDelete);
        if (cancelDeleteButton != null)
            cancelDeleteButton.onClick.RemoveListener(CancelDelete);
        if (deleteCompleteBackButton != null)
            deleteCompleteBackButton.onClick.RemoveListener(CloseDeleteComplete);
        if (saveSlotButtons != null && slotActions != null)
            for (int i = 0; i < saveSlotButtons.Length; i++)
                if (saveSlotButtons[i] != null && i < slotActions.Length && slotActions[i] != null)
                    saveSlotButtons[i].onClick.RemoveListener(slotActions[i]);
    }

    public void OpenSavePanel()
    {
        RefreshSlots();
        SetPage(mainMenuPage, false);
        SetPage(savePanelPage, true);
    }

    public void HandleSlotClick(int slotNumber)
    {
        if (!IsValidSlot(slotNumber) || SaveController.Instance == null || !SaveController.Instance.HasSave(slotNumber))
            return;

        bool isDoubleClick = lastClickedSlot == slotNumber && Time.unscaledTime - lastSlotClickTime <= 0.35f;
        selectedSlot = slotNumber;
        lastClickedSlot = slotNumber;
        lastSlotClickTime = Time.unscaledTime;
        SetSelectedOutline(slotNumber);

        if (isDoubleClick)
        {
            MainMenuFadeController fade = MainMenuFadeController.Instance;
            if (fade != null)
                fade.FadeToBlack(() =>
                {
                    if (SaveController.Instance != null)
                        SaveController.Instance.LoadFromSlot(slotNumber);
                });
            else
                SaveController.Instance.LoadFromSlot(slotNumber);
        }
    }

    public void RequestDelete()
    {
        if (!IsValidSlot(selectedSlot) || SaveController.Instance == null || !SaveController.Instance.HasSave(selectedSlot))
            return;

        deletePending = true;
        if (confirmationMessage != null)
            confirmationMessage.text = "Delete the selected save?";
        if (deleteConfirmation != null)
            deleteConfirmation.SetActive(true);
    }

    private void ConfirmDelete()
    {
        if (!deletePending || !IsValidSlot(selectedSlot) || SaveController.Instance == null)
            return;

        int slotToDelete = selectedSlot;
        deletePending = false;
        SaveController.Instance.Delete(slotToDelete);
        selectedSlot = 0;
        SetSelectedOutline(0);
        if (deleteConfirmation != null)
            deleteConfirmation.SetActive(false);
        if (deleteCompleteMessage != null)
            deleteCompleteMessage.text = "Save Deleted";
        if (deleteCompletePanel != null)
            deleteCompletePanel.SetActive(true);
        RefreshSlots();
    }

    private void CancelDelete()
    {
        deletePending = false;
        if (deleteConfirmation != null)
            deleteConfirmation.SetActive(false);
    }

    private void CloseDeleteComplete()
    {
        if (deleteCompletePanel != null)
            deleteCompletePanel.SetActive(false);
    }

    private void GoBack()
    {
        CancelDelete();
        CloseDeleteComplete();
        SetPage(savePanelPage, false);
        SetPage(mainMenuPage, true);
    }

    private void RefreshSlots()
    {
        for (int i = 0; i < SlotCount; i++)
        {
            SaveData data = SaveController.Instance != null ? SaveController.Instance.Read(i + 1) : null;
            bool occupied = data != null;
            if (slotStatusLabels != null && i < slotStatusLabels.Length && slotStatusLabels[i] != null)
            {
                slotStatusLabels[i].text = occupied ? "OCCUPIED" : "EMPTY";
                slotStatusLabels[i].gameObject.SetActive(!occupied);
            }
            if (slotSceneLabels != null && i < slotSceneLabels.Length && slotSceneLabels[i] != null)
            {
                slotSceneLabels[i].text = occupied ? data.sceneName : string.Empty;
                slotSceneLabels[i].gameObject.SetActive(occupied);
            }
            if (slotDateLabels != null && i < slotDateLabels.Length && slotDateLabels[i] != null)
            {
                slotDateLabels[i].text = occupied ? FormatDate(data.saveDate) : string.Empty;
                slotDateLabels[i].gameObject.SetActive(occupied);
            }
            if (saveSlotButtons != null && i < saveSlotButtons.Length && saveSlotButtons[i] != null)
                saveSlotButtons[i].interactable = occupied;
        }

        // Continue is also the entry point to the existing SavePanel, where an
        // empty slot state can be shown. Keep it clickable even when all slots
        // are empty or no valid save file is present yet.
        if (continueButton != null)
            continueButton.interactable = true;
    }

    private string FormatDate(string value)
    {
        if (DateTime.TryParse(value, out DateTime date))
            return date.ToString("dd MMM yyyy  HH:mm");
        return value;
    }

    private void SetButton(GameObject target, UnityEngine.Events.UnityAction action)
    {
        if (target == null)
            return;
        Button button = target.GetComponent<Button>();
        if (button == null)
            button = target.AddComponent<Button>();
        Graphic graphic = target.GetComponent<Graphic>();
        if (graphic == null)
            graphic = target.GetComponentInChildren<Graphic>();
        if (graphic != null)
            graphic.raycastTarget = true;
        button.targetGraphic = graphic;
        button.onClick.AddListener(action);
    }

    private void RemoveButtonListener(GameObject target, UnityEngine.Events.UnityAction action)
    {
        Button button = target != null ? target.GetComponent<Button>() : null;
        if (button != null)
            button.onClick.RemoveListener(action);
    }

    private void SetPage(GameObject page, bool visible)
    {
        if (page != null)
            page.SetActive(visible);
    }

    private void SetSelectedOutline(int slotNumber)
    {
        if (slotOutlines == null)
            return;
        for (int i = 0; i < slotOutlines.Length; i++)
            if (slotOutlines[i] != null)
                slotOutlines[i].enabled = slotNumber == i + 1;
    }

    private bool IsValidSlot(int slotNumber)
    {
        return slotNumber >= 1 && slotNumber <= SlotCount;
    }

}

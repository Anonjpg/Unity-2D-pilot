
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ChestSlotUI : MonoBehaviour
{
    [Header("Slot References")]
    private Slot slot;

    [SerializeField] private Button slotButton;

    [Header("Item Display")]
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text info;

    [Header("Pick Popup")]
    [SerializeField] private GameObject pickPopup;
    [SerializeField] private Button pickButton;

    private ChestInventoryController chestController;

    public void Initialize(ChestInventoryController controller)
    {
        Item item = GetComponent<Item>();
        chestController = controller;

        slot = GetComponent<Slot>();

        if (slot == null)
        {
            return;
        }

        slotButton.onClick.RemoveListener(OnSlotClicked);
        slotButton.onClick.AddListener(OnSlotClicked);

        pickButton.onClick.RemoveListener(PickItem);
        pickButton.onClick.AddListener(PickItem);

        pickPopup.SetActive(false);

        Refresh();
    }

    public void Refresh()
    {
        if (slot == null || slot.currentItem == null)
        {
            icon.sprite = null;
            icon.enabled = false;
            info.text = "";

            if (pickPopup != null)
                pickPopup.SetActive(false);

            return;
        }

        Item item = slot.currentItem.GetComponent<Item>();

        if (item == null)
        {
            Debug.LogError("Item component tidak ditemukan!");
            return;
        }

        icon.sprite = item.itemIcon;
        icon.enabled = item.itemIcon != null;

        info.text = item.itemName;
    }

    private void OnSlotClicked()
    {
        if (slot.currentItem == null)
            return;

        chestController.CloseAllPopups();
        pickPopup.SetActive(true);
    }

    private void PickItem()
    {
        chestController.TakeItem(slot);
    }

    public void ClosePopup()
    {
        pickPopup.SetActive(false);
    }
}



using UnityEngine;
using System.Collections.Generic;

public class ChestInventoryController : MonoBehaviour
{
    [Header("Chest Settings")]
    [SerializeField] private Transform chestSlots;
    [SerializeField] private GameObject slotPrefab;
    [SerializeField] private int slotCount = 4;

    [Header("Initial Items")]
    [SerializeField] private GameObject[] initialItems;

    [Header("Player Inventory")]
    [SerializeField] private InventoryController playerInventory;

    private readonly List<ChestSlotUI> chestSlotUIs =
        new List<ChestSlotUI>();

    private void Start()
    {
        InitializeChest();
    }

    private void InitializeChest()
    {
        if (chestSlots == null)
        {
            return;
        }

        if (slotPrefab == null)
        {
            return;
        }

        if (chestSlots.childCount == 0)
        {
            for (int i = 0; i < slotCount; i++)
            {
                Instantiate(slotPrefab, chestSlots);
            }
        }

        for (int i = 0; i < initialItems.Length; i++)
        {

            if (initialItems[i] == null)
            {
                continue;
            }

            Slot slot = chestSlots.GetChild(i).GetComponent<Slot>();

            if (slot == null)
            {
                continue;
            }

            GameObject item = Instantiate(initialItems[i], slot.transform, false);

            UnityEngine.UI.Image itemImage = item.GetComponent<UnityEngine.UI.Image>();

            if (itemImage != null)
            {
                itemImage.enabled = false;
            }
            
            slot.currentItem = item;

            SetItemTransform(item);
        }

        SetupChestSlots();
    }

    private void SetupChestSlots()
    {
        chestSlotUIs.Clear();

        foreach (Transform child in chestSlots)
        {
            ChestSlotUI slotUI = child.GetComponent<ChestSlotUI>();

            if (slotUI != null)
            {
                slotUI.Initialize(this);
                chestSlotUIs.Add(slotUI);
            }
        }
    }

    public bool TakeItem(Slot chestSlot)
    {
        if (chestSlot == null || chestSlot.currentItem == null)
            return false;

        GameObject item = chestSlot.currentItem;

        // Coba masukkan item ke inventory player
        bool success = playerInventory.TryAddExistingItem(item);

        if (!success)
        {
            return false;
        }

        // Kosongkan slot Chest
        chestSlot.currentItem = null;

        // Perbarui tampilan semua slot
        RefreshChest();



        return true;
    }

    public void CloseAllPopups()
    {
        foreach (ChestSlotUI slotUI in chestSlotUIs)
        {
            slotUI.ClosePopup();
        }
    }

    private void RefreshChest()
    {
        foreach (ChestSlotUI slotUI in chestSlotUIs)
        {
            slotUI.Refresh();
        }
    }

    private void SetItemTransform(GameObject item)
    {
        RectTransform rt = item.GetComponent<RectTransform>();

        if (rt != null)
        {
            rt.anchoredPosition = Vector2.zero;
            rt.localScale = Vector3.one;
            rt.localRotation = Quaternion.identity;
        }
    }
}

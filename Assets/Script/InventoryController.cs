using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryController : MonoBehaviour
{
    private ItemDictionary itemDictionary;
    private Coroutine rebuildRoutine;

    public GameObject inventoryPanel;
    public GameObject slotPrefab;
    public int slotCount;
    public GameObject[] itemPrefab;

    private void Start()
    {
        itemDictionary = FindObjectOfType<ItemDictionary>();
        EnsureSlotLayout();
    }

    private void EnsureSlotLayout()
    {
        if (inventoryPanel == null || slotPrefab == null || slotCount <= 0)
        {
            if (inventoryPanel == null || slotPrefab == null)
                Debug.LogError("InventoryPanel dan SlotPrefab harus dihubungkan untuk menampilkan slot inventory.");
            return;
        }

        InventorySelectionUI selectionUI = FindObjectOfType<InventorySelectionUI>();
        int existingSlotCount = 0;

        for (int i = 0; i < inventoryPanel.transform.childCount; i++)
        {
            Slot slot = inventoryPanel.transform.GetChild(i).GetComponent<Slot>();
            if (slot == null)
                continue;

            existingSlotCount++;
            slot.selectionUI = selectionUI;
        }

        for (int i = existingSlotCount; i < slotCount; i++)
        {
            GameObject slotObject = Instantiate(slotPrefab, inventoryPanel.transform);
            Slot slot = slotObject.GetComponent<Slot>();
            if (slot != null)
                slot.selectionUI = selectionUI;
            else
                Debug.LogError("SlotPrefab tidak memiliki komponen Slot.");
        }
    }

    public bool AddItem(GameObject itemPrefab)
    {
        if (inventoryPanel == null || itemPrefab == null)
            return false;

        foreach (Transform slotTransform in inventoryPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot != null && slot.currentItem == null)
            {
                GameObject item = Instantiate(itemPrefab, slotTransform);
                RectTransform rectTransform = item.GetComponent<RectTransform>();
                if (rectTransform != null)
                {
                    rectTransform.anchoredPosition = Vector2.zero;
                    rectTransform.localScale = new Vector3(1f, 0.8f, 1f);
                }

                slot.currentItem = item;
                return true;
            }
        }

        return false;
    }

    public List<InventorySaveData> GetInventoryItems()
    {
        List<InventorySaveData> savedItems = new List<InventorySaveData>();
        if (inventoryPanel == null)
            return savedItems;

        for (int i = 0; i < inventoryPanel.transform.childCount; i++)
        {
            Transform slotTransform = inventoryPanel.transform.GetChild(i);
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot == null || slot.currentItem == null)
                continue;

            Item item = slot.currentItem.GetComponent<Item>();
            if (item == null)
            {
                Debug.LogWarning($"Item pada slot {i} tidak memiliki komponen Item; dilewati saat menyimpan.");
                continue;
            }

            savedItems.Add(new InventorySaveData
            {
                itemID = item.ID,
                slotIndex = i
            });
        }

        return savedItems;
    }

    public void SetInventoryItem(List<InventorySaveData> inventorySaveData)
    {
        if (inventoryPanel == null)
        {
            Debug.LogError("InventoryPanel belum dihubungkan pada InventoryController.");
            return;
        }

        if (slotPrefab == null || slotCount < 0)
        {
            Debug.LogError("SlotPrefab belum dihubungkan atau SlotCount tidak valid.");
            return;
        }

        if (rebuildRoutine != null)
            StopCoroutine(rebuildRoutine);

        rebuildRoutine = StartCoroutine(RebuildInventory(inventorySaveData));
    }

    private IEnumerator RebuildInventory(List<InventorySaveData> inventorySaveData)
    {
        // Destroy is deferred to the end of the frame. Wait before creating
        // the replacement slots so saved slot indices map to the new layout.
        for (int i = inventoryPanel.transform.childCount - 1; i >= 0; i--)
            Destroy(inventoryPanel.transform.GetChild(i).gameObject);

        yield return null;

        itemDictionary = FindObjectOfType<ItemDictionary>();
        if (itemDictionary == null && inventorySaveData != null && inventorySaveData.Count > 0)
            Debug.LogError("ItemDictionary tidak ditemukan; inventory tidak dapat dipulihkan.");

        InventorySelectionUI selectionUI = FindObjectOfType<InventorySelectionUI>();
        Slot[] slots = new Slot[slotCount];

        for (int i = 0; i < slotCount; i++)
        {
            GameObject slotObject = Instantiate(slotPrefab, inventoryPanel.transform);
            Slot slot = slotObject.GetComponent<Slot>();
            slots[i] = slot;
            if (slot != null)
                slot.selectionUI = selectionUI;
        }

        if (inventorySaveData != null)
        {
            HashSet<int> restoredSlotIndices = new HashSet<int>();
            foreach (InventorySaveData data in inventorySaveData)
            {
                if (data == null || data.slotIndex < 0 || data.slotIndex >= slots.Length)
                {
                    Debug.LogWarning("Data inventory memiliki indeks slot tidak valid; item dilewati.");
                    continue;
                }

                if (!restoredSlotIndices.Add(data.slotIndex))
                {
                    Debug.LogWarning($"Save berisi lebih dari satu item untuk slot {data.slotIndex}; duplikat dilewati.");
                    continue;
                }

                Slot slot = slots[data.slotIndex];
                if (slot == null)
                {
                    Debug.LogWarning($"Slot {data.slotIndex} tidak memiliki komponen Slot; item dilewati.");
                    continue;
                }

                GameObject prefab = itemDictionary != null
                    ? itemDictionary.GetItemPrefab(data.itemID)
                    : null;
                if (prefab == null)
                    continue;

                GameObject item = Instantiate(prefab, slot.transform);
                RectTransform rectTransform = item.GetComponent<RectTransform>();
                if (rectTransform != null)
                {
                    rectTransform.anchoredPosition = Vector2.zero;
                    rectTransform.localScale = new Vector3(1f, 0.8f, 1f);
                }

                slot.currentItem = item;
            }
        }

        rebuildRoutine = null;
    }

    public bool TryAddExistingItem(GameObject item)
    {
        if (inventoryPanel == null || item == null)
            return false;

        foreach (Transform slotTransform in inventoryPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot == null || slot.currentItem != null)
                continue;

            item.transform.SetParent(slotTransform, false);

            RectTransform rectTransform = item.GetComponent<RectTransform>();
            if (rectTransform != null)
            {
                rectTransform.anchoredPosition = Vector2.zero;
                rectTransform.localScale = new Vector3(1f, 0.8f, 1f);
            }

            UnityEngine.UI.Image itemImage = item.GetComponent<UnityEngine.UI.Image>();
            if (itemImage != null)
                itemImage.enabled = true;

            slot.currentItem = item;
            return true;
        }

        return false;
    }
}

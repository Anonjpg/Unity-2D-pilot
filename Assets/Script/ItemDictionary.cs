using UnityEngine;
using System.Collections.Generic;

public class ItemDictionary : MonoBehaviour
{
    public List<Item> itemPrefabs;
    private Dictionary<int, GameObject> itemDictionary;

    private void Awake()
    {
        itemDictionary = new Dictionary<int, GameObject>();
        if (itemPrefabs == null)
            return;

        foreach (Item item in itemPrefabs)
        {
            if (item == null)
                continue;

            if (item.ID <= 0)
            {
                Debug.LogWarning($"Item '{item.name}' memiliki ID tidak valid ({item.ID}) dan tidak ditambahkan ke ItemDictionary.");
                continue;
            }

            if (itemDictionary.ContainsKey(item.ID))
            {
                Debug.LogWarning($"ID item {item.ID} terdaftar lebih dari sekali. Item '{item.name}' dilewati.");
                continue;
            }

            itemDictionary.Add(item.ID, item.gameObject);
        }
    }

    public GameObject GetItemPrefab(int itemID)
    {
        if (itemDictionary == null)
            return null;

        itemDictionary.TryGetValue(itemID, out GameObject prefab);
        if (prefab == null)
        {
            Debug.LogWarning($"Item with ID {itemID} not found in dictionary");
        }
        return prefab;
    }
}

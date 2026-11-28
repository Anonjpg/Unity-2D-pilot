using System;
using UnityEngine;

public class ChestNotif : MonoBehaviour
{
    [SerializeField] private InventoryTransition inventoryTransition;
    [SerializeField] private GameObject puzzleUIPanel;

    public void OpenChest()
    {
        gameObject.SetActive(false);

        inventoryTransition.OpenChest();

        puzzleUIPanel.SetActive(false);

    }
}

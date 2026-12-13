using UnityEngine;
using UnityEngine.EventSystems;

public class SaveSlotClickHandler : MonoBehaviour, IPointerClickHandler
{
    [SerializeField, Range(1, 3)] private int slotNumber = 1;

    private SaveSlotUIController controller;

    private void Awake()
    {
        controller = GetComponentInParent<SaveSlotUIController>();
        if (controller == null)
            Debug.LogError($"SaveSlotUIController tidak ditemukan untuk {name}.");
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (controller != null)
            controller.HandleSlotClick(slotNumber, eventData.clickCount);
    }
}

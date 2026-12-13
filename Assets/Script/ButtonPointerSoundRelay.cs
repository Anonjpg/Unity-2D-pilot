using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Forwards pointer events from one Button to MainMenuButtonSound.</summary>
public class ButtonPointerSoundRelay : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    private MainMenuButtonSound soundController;

    public void Initialize(MainMenuButtonSound controller)
    {
        soundController = controller;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (soundController != null)
            soundController.PlayHover();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (soundController != null && eventData.button == PointerEventData.InputButton.Left)
            soundController.PlayClick();
    }
}

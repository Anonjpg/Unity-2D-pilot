using UnityEngine;
using System.Collections;

public class InventoryTransition : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject inventoryUIRoot;
    [SerializeField] private GameObject chestPanel;
    [SerializeField] private CanvasGroup fadeCanvas;

    [Header("Settings")]
    [SerializeField] private float fadeDuration = 0.3f;
    [SerializeField] private KeyCode inventoryKey = KeyCode.I;

    private bool isOpen;
    private bool isTransitioning;
    private float previousTimeScale = 1f;

    private void Start()
    {
        inventoryUIRoot.SetActive(false);
        chestPanel.SetActive(false);

        fadeCanvas.alpha = 0f;
        fadeCanvas.blocksRaycasts = false;

        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (Input.GetKeyDown(inventoryKey))
        {
            if (isOpen)
                CloseInventory();
            else
                OpenInventory();
        }
    }

    // Inventory biasa
    public void OpenInventory()
    {
        if (isTransitioning || isOpen)
            return;

        StartCoroutine(OpenRoutine(false));
    }

    // Inventory dengan Chest
    public void OpenChest()
    {
        if (isTransitioning || isOpen)
            return;

        StartCoroutine(OpenRoutine(true));
    }

    private IEnumerator OpenRoutine(bool showChest)
    {
        isTransitioning = true;

        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        // Fade ke hitam
        yield return Fade(0f, 1f);

        // Aktifkan inventory
        inventoryUIRoot.SetActive(true);

        // Tampilkan atau sembunyikan Chest
        chestPanel.SetActive(showChest);

        isOpen = true;

        // Fade kembali
        yield return Fade(1f, 0f);

        fadeCanvas.blocksRaycasts = false;
        isTransitioning = false;
    }

    public void CloseInventory()
    {
        if (isTransitioning || !isOpen)
            return;

        StartCoroutine(CloseRoutine());
    }

    private IEnumerator CloseRoutine()
    {
        isTransitioning = true;

        yield return Fade(0f, 1f);

        chestPanel.SetActive(false);
        inventoryUIRoot.SetActive(false);

        isOpen = false;

        // Lanjutkan gameplay
        Time.timeScale = previousTimeScale;

        yield return Fade(1f, 0f);

        fadeCanvas.blocksRaycasts = false;
        isTransitioning = false;
    }

    private IEnumerator Fade(float startAlpha, float endAlpha)
    {
        fadeCanvas.blocksRaycasts = true;

        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;

            fadeCanvas.alpha = Mathf.Lerp(
                startAlpha,
                endAlpha,
                timer / fadeDuration
            );

            yield return null;
        }

        fadeCanvas.alpha = endAlpha;
    }
}

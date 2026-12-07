
using UnityEngine;
using System.Collections;

public class SavePanel : MonoBehaviour
{
    [Header("Save UI")]
    [SerializeField] private GameObject SaveCanvas;

    [Header("Fade Overlay")]
    [SerializeField] private GameObject fadeOverlay;
    [SerializeField] private CanvasGroup fadeCanvasGroup;

    [Header("Fade Settings")]
    [SerializeField] private float fadeDuration = 0.5f;

    public bool playerinRange;

    private bool isOpen;
    private bool isTransitioning;
    private float previousTimeScale = 1f;

    void Start()
    {
        playerinRange = false;
        isOpen = false;

        SaveCanvas.SetActive(false);
        fadeOverlay.SetActive(false);

        fadeCanvasGroup.alpha = 0f;
        fadeCanvasGroup.blocksRaycasts = false;
        fadeCanvasGroup.interactable = false;
    }

    void Update()
    {
        if (!playerinRange || isTransitioning)
            return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (isOpen)
                CloseSavePanel();
            else
                OpenSavePanel();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerinRange = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerinRange = false;
    }

    public void OpenSavePanel()
    {
        if (isOpen || isTransitioning)
            return;

        isOpen = true;
        isTransitioning = true;

        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        // Tampilkan UI terlebih dahulu
        SaveCanvas.SetActive(true);

        // Tampilkan layar hitam di atas UI
        fadeOverlay.SetActive(true);
        fadeCanvasGroup.alpha = 1f;
        fadeCanvasGroup.blocksRaycasts = true;

        StartCoroutine(FadeOutOverlay());
    }

    public void CloseSavePanel()
    {
        if (!isOpen || isTransitioning)
            return;

        isOpen = false;
        isTransitioning = true;

        StartCoroutine(CloseSequence());
    }

    private IEnumerator CloseSequence()
    {
        // Fade in: layar menjadi hitam
        yield return StartCoroutine(FadeOverlay(1f));

        // Sembunyikan UI ketika layar sudah hitam
        SaveCanvas.SetActive(false);

        // Fade out: kembali memperlihatkan gameplay
        yield return StartCoroutine(FadeOverlay(0f));

        fadeOverlay.SetActive(false);

        fadeCanvasGroup.blocksRaycasts = false;

        Time.timeScale = previousTimeScale;

        isTransitioning = false;
    }

    private IEnumerator FadeOutOverlay()
    {
        yield return StartCoroutine(FadeOverlay(0f));

        fadeCanvasGroup.blocksRaycasts = false;

        isTransitioning = false;
    }

    private IEnumerator FadeOverlay(float targetAlpha)
    {
        float startAlpha = fadeCanvasGroup.alpha;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                elapsed / fadeDuration
            );

            fadeCanvasGroup.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                progress
            );

            yield return null;
        }

        fadeCanvasGroup.alpha = targetAlpha;
    }

    public void ExitUI()
    {
        CloseSavePanel();
    }

    private void OnDisable()
    {
        if (isOpen)
            Time.timeScale = previousTimeScale;
    }
}

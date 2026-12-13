using System;
using System.Collections;
using UnityEngine;

/// <summary>Controls the black overlay used while entering and leaving the main menu.</summary>
public class MainMenuFadeController : MonoBehaviour
{
    public static MainMenuFadeController Instance { get; private set; }

    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField, Min(0f)] private float menuRevealDuration = 1f;
    [SerializeField, Min(0f)] private float transitionToBlackDuration = 1f;

    private bool isTransitioning;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
        {
            Debug.LogError("MainMenuFadeController membutuhkan CanvasGroup pada GameObject yang sama.", this);
            enabled = false;
            return;
        }

        canvasGroup.alpha = 1f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = true;
    }

    private void Start()
    {
        if (enabled)
            StartCoroutine(RevealMenu());
    }

    private IEnumerator RevealMenu()
    {
        yield return FadeTo(0f, menuRevealDuration);
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = false;
    }

    public void FadeToBlack(Action whenBlack)
    {
        if (!enabled || isTransitioning)
            return;

        isTransitioning = true;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = true;
        StartCoroutine(TransitionToBlack(whenBlack));
    }

    private IEnumerator TransitionToBlack(Action whenBlack)
    {
        yield return FadeTo(1f, transitionToBlackDuration);
        whenBlack?.Invoke();
    }

    private IEnumerator FadeTo(float targetAlpha, float duration)
    {
        float startAlpha = canvasGroup.alpha;
        if (duration <= 0f)
        {
            canvasGroup.alpha = targetAlpha;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, Mathf.Clamp01(elapsed / duration));
            yield return null;
        }

        canvasGroup.alpha = targetAlpha;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}

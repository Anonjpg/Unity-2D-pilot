
using UnityEngine;
using System.Collections;

public class SceneTransition : MonoBehaviour
{
    [Header("Transition Settings")]
    [SerializeField] private CanvasGroup fadePanel;
    [SerializeField] private float fadeDuration = 1.5f;
    [SerializeField] private float blackScreenDelay = 2.5f;
    [SerializeField] private string defaultTargetSceneName;

    public void GoToLoadingScene()
    {
        GoToLoadingScene(defaultTargetSceneName);
    }

    public void GoToLoadingScene(string targetSceneName)
    {
        if (!LoadingSceneManager.IsSceneAvailable(targetSceneName))
        {
            Debug.LogError($"Scene tujuan '{targetSceneName}' tidak ada di Build Settings.", this);
            return;
        }

        StartCoroutine(FadeAndLoad(targetSceneName));
    }

    private IEnumerator FadeAndLoad(string targetSceneName)
    {
        fadePanel.gameObject.SetActive(true);

        float elapsed = 0f;

        // Fade menjadi hitam
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            fadePanel.alpha = Mathf.Clamp01(
                elapsed / fadeDuration
            );

            yield return null;
        }

        fadePanel.alpha = 1f;

        // Menahan layar hitam selama beberapa detik
        yield return new WaitForSecondsRealtime(blackScreenDelay);

        // Masuk ke Loading Scene
        if (SaveController.Instance != null)
            SaveController.Instance.CacheInventoryForSceneTransition();

        LoadingSceneManager.LoadTargetScene(targetSceneName);
    }
}

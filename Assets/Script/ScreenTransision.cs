
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneTransition : MonoBehaviour
{
    [Header("Transition Settings")]
    [SerializeField] private CanvasGroup fadePanel;
    [SerializeField] private float fadeDuration = 1.5f;
    [SerializeField] private float blackScreenDelay = 2.5f;

    public void GoToLoadingScene()
    {
        StartCoroutine(FadeAndLoad());
    }

    private IEnumerator FadeAndLoad()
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
        SceneManager.LoadScene("LoadingScreen");
    }
}

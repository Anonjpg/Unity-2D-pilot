
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class LoadingSceneManager : MonoBehaviour
{
    private static string requestedSceneName;

    [Header("Loading Settings")]
    [SerializeField] private string nextSceneName = "Act2_Apartment";
    [SerializeField] private Slider loadingSlider;
    [SerializeField] private TMP_Text loadingText;

    [Header("Animation")]
    [SerializeField] private float dotInterval = 0.5f;
    [SerializeField] private float minimumLoadingTime = 2.5f;

    private void Start()
    {
        if (!string.IsNullOrWhiteSpace(requestedSceneName))
        {
            nextSceneName = requestedSceneName;
            requestedSceneName = null;
        }

        if (!IsSceneAvailable(nextSceneName))
        {
            Debug.LogError($"Scene tujuan '{nextSceneName}' tidak ada di Build Settings.", this);
            enabled = false;
            return;
        }

        StartCoroutine(LoadNextScene());
        StartCoroutine(AnimateLoadingText());
    }

    /// <summary>Loads the shared loading screen, then sends it to the requested scene.</summary>
    public static bool LoadTargetScene(string targetSceneName)
    {
        if (!IsSceneAvailable(targetSceneName))
        {
            Debug.LogError($"Scene tujuan '{targetSceneName}' tidak ada di Build Settings.");
            return false;
        }

        string requestedTarget = targetSceneName.Trim();
        if (requestedTarget == "LoadingScreen")
        {
            Debug.LogError("LoadingScreen tidak bisa menjadi scene tujuan dirinya sendiri.");
            return false;
        }

        requestedSceneName = requestedTarget;
        SceneManager.LoadScene("LoadingScreen");
        return true;
    }

    public static bool IsSceneAvailable(string sceneName)
    {
        return !string.IsNullOrWhiteSpace(sceneName) &&
               Application.CanStreamedLevelBeLoaded(sceneName.Trim());
    }

    private IEnumerator LoadNextScene()
    {
        float startTime = Time.realtimeSinceStartup;

        AsyncOperation operation =
            SceneManager.LoadSceneAsync(nextSceneName);

        operation.allowSceneActivation = false;

        while (!operation.isDone)
        {
            // Unity progress berhenti di 0.9 sebelum aktivasi.
            float progress = Mathf.Clamp01(operation.progress / 0.9f);

            if (loadingSlider != null)
                loadingSlider.value = progress;

            bool enoughTime =
                Time.realtimeSinceStartup - startTime >= minimumLoadingTime;

            if (operation.progress >= 0.9f && enoughTime)
            {
                if (loadingSlider != null)
                    loadingSlider.value = 1f;
                operation.allowSceneActivation = true;
            }

            yield return null;
        }
    }

    private IEnumerator AnimateLoadingText()
    {
        if (loadingText == null)
            yield break;

        int dots = 0;

        while (true)
        {
            dots = (dots + 1) % 4;

            loadingText.text = "Loading" + new string('.', dots);

            yield return new WaitForSecondsRealtime(dotInterval);
        }
    }
}

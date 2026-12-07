
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class LoadingSceneManager : MonoBehaviour
{
    [Header("Loading Settings")]
    [SerializeField] private string nextSceneName = "Act2_Apartment";
    [SerializeField] private Slider loadingSlider;
    [SerializeField] private TMP_Text loadingText;

    [Header("Animation")]
    [SerializeField] private float dotInterval = 0.5f;
    [SerializeField] private float minimumLoadingTime = 2.5f;

    private void Start()
    {
        StartCoroutine(LoadNextScene());
        StartCoroutine(AnimateLoadingText());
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

            loadingSlider.value = progress;

            bool enoughTime =
                Time.realtimeSinceStartup - startTime >= minimumLoadingTime;

            if (operation.progress >= 0.9f && enoughTime)
            {
                loadingSlider.value = 1f;
                operation.allowSceneActivation = true;
            }

            yield return null;
        }
    }

    private IEnumerator AnimateLoadingText()
    {
        int dots = 0;

        while (true)
        {
            dots = (dots + 1) % 4;

            loadingText.text = "Loading" + new string('.', dots);

            yield return new WaitForSecondsRealtime(dotInterval);
        }
    }
}

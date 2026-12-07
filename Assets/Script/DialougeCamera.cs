using UnityEngine;
using Unity.Cinemachine;
using System.Collections;

public class DialogueCamera : MonoBehaviour
{
    [Header("Cinemachine")]
    [SerializeField] private CinemachineCamera virtualCamera;
    [SerializeField] private CinemachineConfiner2D confiner2D;

    private CinemachinePositionComposer positionComposer;

    [Header("Fade")]
    [SerializeField] private CanvasGroup fadeOverlay;
    [SerializeField] private float fadeDuration = 0.7f;

    [Header("Default Dialogue Camera")]
    [SerializeField] private float dialogueZoom = 23f;
    [SerializeField] private Vector3 dialogueOffset;

    [Header("Aim Camera")]
    [SerializeField] private AimCameraController aimCameraController;

    private float originalZoom;
    private Vector3 originalOffset;
    private bool originalConfinerState;

    private Coroutine transitionCoroutine;

    void Start()
    {
        positionComposer =
            virtualCamera.GetComponent<CinemachinePositionComposer>();

        if (positionComposer == null)
        {
            Debug.LogError("Position Composer tidak ditemukan!");
            enabled = false;
            return;
        }

        originalZoom = virtualCamera.Lens.OrthographicSize;
        originalOffset = positionComposer.TargetOffset;

        if (confiner2D != null)
            originalConfinerState = confiner2D.enabled;

        fadeOverlay.alpha = 0f;
        fadeOverlay.blocksRaycasts = false;
    }

    // Default dialogue camera
    public void ZoomForDialogue()
    {
        ZoomForDialogue(dialogueZoom, dialogueOffset);
    }

    // Dialogue camera with custom settings
    public void ZoomForDialogue(float zoom, Vector3 offset)
    {
        if (aimCameraController != null)
            aimCameraController.dialogueActive = true;

        if (transitionCoroutine != null)
            StopCoroutine(transitionCoroutine);

        transitionCoroutine = StartCoroutine(
            ChangeCamera(zoom, offset, false)
        );
    }

    // Change camera settings during dialogue
    public void SetDialogueView(float zoom, Vector3 offset)
    {
        var lens = virtualCamera.Lens;

        lens.OrthographicSize = zoom;

        virtualCamera.Lens = lens;

        positionComposer.TargetOffset = offset;
    }

    // Restore original camera
    public void ResetZoom()
    {
        if (transitionCoroutine != null)
            StopCoroutine(transitionCoroutine);

        transitionCoroutine = StartCoroutine(
            ChangeCamera(originalZoom, originalOffset, true)
        );
    }

    IEnumerator ChangeCamera(
        float zoom,
        Vector3 offset,
        bool restoreConfiner
    )
    {
        fadeOverlay.blocksRaycasts = true;

        // Fade to black
        yield return StartCoroutine(Fade(1f));

        // Update Confiner
        if (confiner2D != null)
        {
            confiner2D.enabled = restoreConfiner
                ? originalConfinerState
                : false;
        }

        // Change camera
        var lens = virtualCamera.Lens;

        lens.OrthographicSize = zoom;

        virtualCamera.Lens = lens;

        positionComposer.TargetOffset = offset;

        if (confiner2D != null && confiner2D.enabled)
            confiner2D.InvalidateLensCache();

        // Give Cinemachine time to update
        yield return null;
        yield return new WaitForEndOfFrame();

        // Resume aim camera only after restoring camera settings
        if (restoreConfiner && aimCameraController != null)
            aimCameraController.dialogueActive = false;

        // Fade back to scene
        yield return StartCoroutine(Fade(0f));

        fadeOverlay.blocksRaycasts = false;

        transitionCoroutine = null;
    }

    IEnumerator Fade(float targetAlpha)
    {
        float startAlpha = fadeOverlay.alpha;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / fadeDuration);

            fadeOverlay.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                t
            );

            yield return null;
        }

        fadeOverlay.alpha = targetAlpha;
    }
}

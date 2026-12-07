using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using Unity.VisualScripting;
using System;

public class DialogueManager : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] private DialogueCamera dialogueCamera;

    [Header("Dialogue UI")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private CanvasGroup dialogueCanvasGroup;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private Button continueButton;
    [SerializeField] private SceneTransition sceneTransition;

    [Header("Player")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private Transform playerTransform;

    [Header("Typing Settings")]
    [SerializeField] private float typingSpeed = 0.04f;

    [Header("Fade Settings")]
    [SerializeField, Min(0f)] private float fadeInDuration = 0.35f;
    [SerializeField, Min(0f)] private float fadeOutDuration = 0.35f;

    private DialogueData currentDialogue;
    private GameObject activeNPC;
    private Action onDialogueComplete;

    private bool npcWasActive;
    private bool isTyping;
    private bool isFading;
    private bool isDialogueActive;

    private int index;

    private Coroutine typingCoroutine;
    private Coroutine fadeCoroutine;

    void Start()
    {
        dialoguePanel.SetActive(false);

        if (dialogueCanvasGroup != null)
        {
            dialogueCanvasGroup.alpha = 0f;
            dialogueCanvasGroup.interactable = false;
            dialogueCanvasGroup.blocksRaycasts = false;
        }

        if (continueButton != null)
            continueButton.onClick.AddListener(HandleAdvance);
    }

    void OnDestroy()
    {
        if (continueButton != null)
            continueButton.onClick.RemoveListener(HandleAdvance);
    }

    void Update()
    {
        if (isDialogueActive &&
            Input.GetKeyDown(KeyCode.Space))
        {
            HandleAdvance();
        }
    }

    // Start dialogue using ScriptableObject
    public void StartDialogue(DialogueData dialogueData, GameObject npc = null, Action onComplete = null)
    {
        if (isDialogueActive)
            return;

        if (dialogueData == null ||
            dialogueData.dialogueLines == null ||
            dialogueData.dialogueLines.Length == 0)
        {
            return;
        }

        onDialogueComplete = onComplete;

        currentDialogue = dialogueData;
        activeNPC = npc;

        index = 0;
        isTyping = false;
        isFading = false;
        isDialogueActive = true;

        // Remember NPC's original active state
        if (activeNPC != null)
        {
            npcWasActive = activeNPC.activeSelf;
            activeNPC.SetActive(true);
        }

        dialoguePanel.SetActive(true);

        if (dialogueCanvasGroup != null)
        {
            dialogueCanvasGroup.alpha = 0f;
            dialogueCanvasGroup.interactable = false;
            dialogueCanvasGroup.blocksRaycasts = false;
        }

        // Lock player movement
        if (playerMovement != null)
            playerMovement.SetMovementLocked(true);

        // Initial camera configuration
        DialogueData.DialogueLine firstLine =
            currentDialogue.dialogueLines[0];

        if (dialogueCamera != null)
        {
            if (firstLine.changeCamera)
            {
                dialogueCamera.ZoomForDialogue(
                    firstLine.orthographicSize,
                    firstLine.cameraTargetOffset
                );
            }
            else
            {
                dialogueCamera.ZoomForDialogue();
            }
        }

        fadeCoroutine = StartCoroutine(
            FadeDialogue(1f, fadeInDuration)
        );

        ShowLine();
    }

    void ShowLine()
    {
        if (currentDialogue == null)
            return;

        if (index >= currentDialogue.dialogueLines.Length)
            return;

        DialogueData.DialogueLine currentLine =
            currentDialogue.dialogueLines[index];

        if (currentLine == null)
        {
            NextDialogue();
            return;
        }

        // Update speaker name
        if (nameText != null)
            nameText.text = currentLine.speakerName;

        // Change camera after the first dialogue line
        if (index > 0 &&
            currentLine.changeCamera &&
            dialogueCamera != null)
        {
            dialogueCamera.SetDialogueView(
                currentLine.orthographicSize,
                currentLine.cameraTargetOffset
            );
        }

        // Change player position
        if (currentLine.changePlayerPosition &&
            playerTransform != null)
        {
            playerTransform.position = currentLine.playerPosition;
        }

        // Change NPC position
        if (currentLine.changeNPCPosition &&
            activeNPC != null)
        {
            activeNPC.transform.position = currentLine.npcPosition;
        }

        // Start typing effect
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(
            TypeSentence(currentLine.text)
        );
    }

    IEnumerator TypeSentence(string sentence)
    {
        isTyping = true;

        dialogueText.text = sentence;
        dialogueText.maxVisibleCharacters = 0;

        dialogueText.ForceMeshUpdate();

        int totalCharacters =
            dialogueText.textInfo.characterCount;

        for (int i = 0; i < totalCharacters; i++)
        {
            dialogueText.maxVisibleCharacters = i + 1;

            yield return new WaitForSeconds(typingSpeed);
        }

        dialogueText.maxVisibleCharacters = totalCharacters;

        isTyping = false;
        typingCoroutine = null;
    }

    void HandleAdvance()
    {
        if (!isDialogueActive || isFading)
            return;

        if (isTyping)
        {
            if (typingCoroutine != null)
                StopCoroutine(typingCoroutine);

            dialogueText.maxVisibleCharacters =
                dialogueText.textInfo.characterCount;

            isTyping = false;
            typingCoroutine = null;
        }
        else
        {
            NextDialogue();
        }
    }

    void NextDialogue()
    {
        index++;

        if (index < currentDialogue.dialogueLines.Length)
        {
            ShowLine();
        }
        else
        {
            EndDialogue();
        }
    }

    void EndDialogue()
    {
        activeNPC.SetActive(false);

        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(
            FadeDialogue(0f, fadeOutDuration)
        );

    }

    IEnumerator FadeDialogue(float targetAlpha, float duration)
    {
        isFading = true;

        if (dialogueCanvasGroup == null)
        {
            FinishFade(targetAlpha);
            yield break;
        }

        float startAlpha = dialogueCanvasGroup.alpha;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            dialogueCanvasGroup.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                elapsed / duration
            );

            yield return null;
        }

        dialogueCanvasGroup.alpha = targetAlpha;

        FinishFade(targetAlpha);
    }

    void FinishFade(float targetAlpha)
    {
        isFading = false;
        fadeCoroutine = null;

        if (dialogueCanvasGroup != null)
        {
            bool visible = targetAlpha > 0f;

            dialogueCanvasGroup.interactable = visible;
            dialogueCanvasGroup.blocksRaycasts = visible;
        }

        if (targetAlpha <= 0f)
        {
            dialoguePanel.SetActive(false);

            // Restore NPC's original active state
            if (activeNPC != null)
                activeNPC.SetActive(npcWasActive);

            activeNPC = null;
            currentDialogue = null;

            if (dialogueCamera != null)
                dialogueCamera.ResetZoom();

            if (playerMovement != null)
                playerMovement.SetMovementLocked(false);

            isDialogueActive = false;

            Action callback = onDialogueComplete;
            onDialogueComplete = null;

            callback?.Invoke();
        }
    }
}

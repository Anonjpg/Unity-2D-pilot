
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class HistoryUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject historyPanel;
    [SerializeField] private GameObject backgroundOverlay;

    [SerializeField] private TMP_Text dateText;
    [SerializeField] private TMP_Text contentText;

    public bool IsOpen { get; private set; }

    private HistoricalFragment currentFragment;
    private int openedFrame = -1;
    private int inputBlockedThroughFrame = -1;

    public bool CanOpen => Time.frameCount > inputBlockedThroughFrame;

    private void Start()
    {
        historyPanel.SetActive(false);

        if (backgroundOverlay != null)
            backgroundOverlay.SetActive(false);

        IsOpen = false;
    }

    private void Update()
    {
        if (!IsOpen || Time.frameCount == openedFrame || Keyboard.current == null)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            CloseHistory();
        }
    }

    public void ShowHistory(HistoricalFragment fragment)
    {
        if (IsOpen || fragment == null || !CanOpen)
            return;

        currentFragment = fragment;

        dateText.text = fragment.historicalDate;
        contentText.text = fragment.content;

        // Pause game
        Time.timeScale = 0f;

        // Show UI
        if (backgroundOverlay != null)
            backgroundOverlay.SetActive(true);

        historyPanel.SetActive(true);

        IsOpen = true;
        openedFrame = Time.frameCount;
    }

    public void CloseHistory()
    {
        if (!IsOpen)
            return;

        Time.timeScale = 1f;

        // Hide UI
        historyPanel.SetActive(false);

        if (backgroundOverlay != null)
            backgroundOverlay.SetActive(false);

        IsOpen = false;
        inputBlockedThroughFrame = Time.frameCount;

        // Restore game speed
     
        // Finish reading
        HistoricalFragment fragment = currentFragment;
        currentFragment = null;

        if (fragment != null)
            fragment.OnReadComplete();
    }
}

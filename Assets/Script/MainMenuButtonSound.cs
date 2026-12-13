using UnityEngine;
using UnityEngine.UI;

/// <summary>Plays optional hover and click clips for every uGUI Button in MainMenu.</summary>
[DisallowMultipleComponent]
public class MainMenuButtonSound : MonoBehaviour
{
    [Header("Assign these clips in the Inspector")]
    [SerializeField] private AudioClip hoverSound;
    [SerializeField] private AudioClip clickSound;
    [SerializeField, Range(0f, 1f)] private float volume = 1f;
    [SerializeField] private AudioSource audioSource;

    private void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
    }

    private void Start()
    {
        // Scan after all Awake methods so runtime-created SavePanel Buttons are included.
        Button[] buttons = FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (Button button in buttons)
        {
            if (button == null || button.gameObject.scene != gameObject.scene)
                continue;

            ButtonPointerSoundRelay relay = button.GetComponent<ButtonPointerSoundRelay>();
            if (relay == null)
                relay = button.gameObject.AddComponent<ButtonPointerSoundRelay>();

            relay.Initialize(this);
        }
    }

    public void PlayHover()
    {
        Play(hoverSound);
    }

    public void PlayClick()
    {
        Play(clickSound);
    }

    private void Play(AudioClip clip)
    {
        if (clip != null && audioSource != null)
            audioSource.PlayOneShot(clip, volume);
    }
}

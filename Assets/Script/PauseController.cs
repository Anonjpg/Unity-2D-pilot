using UnityEngine;

public class PauseController : MonoBehaviour
{
    public GameObject PausePanel;

    void Start()
    {
        PausePanel.SetActive(false);
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            PausePanel.SetActive(!PausePanel.activeSelf);
            Time.timeScale = PausePanel.activeSelf ? 0f : 1f;
        }
    }

    public void ExitGame()
    {
        Time.timeScale = 1f;
        LoadingSceneManager.LoadTargetScene("MainMenu");
    }

    public void Continue()
    {
        PausePanel.SetActive(false);
        Time.timeScale = 1f;
    }
}

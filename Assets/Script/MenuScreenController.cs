using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuScreenController : MonoBehaviour
{
    public void NewGame()
    {
        SceneManager.LoadSceneAsync("pilot");
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}

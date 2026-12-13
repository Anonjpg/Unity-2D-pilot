using UnityEngine;

public class MenuScreenController : MonoBehaviour
{
    public void NewGame()
    {
        MainMenuFadeController fade = MainMenuFadeController.Instance;
        if (fade != null)
            fade.FadeToBlack(LoadNewGame);
        else
            LoadNewGame();
    }

    private void LoadNewGame()
    {
        if (SaveController.Instance != null)
            SaveController.Instance.ClearTransitionInventory();

        LoadingSceneManager.LoadTargetScene("pilot");
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}

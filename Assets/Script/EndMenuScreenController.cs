using UnityEngine;

public class EndMenuScreenController : MonoBehaviour
{
    public void ToMainMenu()
    {
        LoadingSceneManager.LoadTargetScene("MainMenu");
    }
}

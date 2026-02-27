using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // Just for main menu functions

    #region ButtonFunctions
    public void PlayButton()
    {
        SceneManager.LoadScene("FlappyGame");
    }

    public void QuitButton()
    {
        Application.Quit();
    }
    #endregion
}

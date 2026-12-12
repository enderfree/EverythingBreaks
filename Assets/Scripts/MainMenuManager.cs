using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    public void StartClicked()
    {
        MainChar.gamemode = Gamemodes.tankControl;
        UnityEngine.SceneManagement.SceneManager.LoadScene("PlaceHolderPachinko");
    }

    public void PachinkoClicked()
    {
        MainChar.gamemode = Gamemodes.pachinko;
        UnityEngine.SceneManagement.SceneManager.LoadScene("PlaceHolderPachinko");
    }

    public void BreakoutClicked()
    {
        MainChar.gamemode = Gamemodes.breakout;
        UnityEngine.SceneManagement.SceneManager.LoadScene("PlaceHolderPachinko");
    }

    public void QuitClicked()
    {
        Application.Quit();
    }
}

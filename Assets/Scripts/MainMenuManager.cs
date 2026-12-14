using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    public void StartClicked()
    {
        MainChar.gamemode = Gamemodes.tankControl;
        MainChar.spawnPosition = new Vector3(60.04f, 1.52f, 0f);
        UnityEngine.SceneManagement.SceneManager.LoadScene("PlaceHolderPachinko");
    }

    public void PachinkoClicked()
    {
        MainChar.gamemode = Gamemodes.pachinko;
        MainChar.spawnPosition = new Vector3(60.04f, 1.52f, 0f);
        UnityEngine.SceneManagement.SceneManager.LoadScene("PlaceHolderPachinko");
    }

    public void BreakoutClicked()
    {
        MainChar.gamemode = Gamemodes.breakout;
        MainChar.spawnPosition = new Vector3(0f, -3, 0f);
        UnityEngine.SceneManagement.SceneManager.LoadScene("PlaceHolderPachinko");
    }

    public void QuitClicked()
    {
        Application.Quit();
    }
}

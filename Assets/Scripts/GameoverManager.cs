using UnityEngine;

public class GameoverManager : MonoBehaviour
{
    public void MainMenuClicked()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
}

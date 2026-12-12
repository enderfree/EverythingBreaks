using UnityEngine;
using TMPro;

public class GameoverManager : MonoBehaviour
{
    // Fields
    [SerializeField] private TMP_Text statsMessage;

    public static int score = 0;

    // Monobehavior
    private void Awake()
    {
        statsMessage.text = "You've dealt " + score + "$ of damage!";
    }

    // Buttons
    public void MainMenuClicked()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
}

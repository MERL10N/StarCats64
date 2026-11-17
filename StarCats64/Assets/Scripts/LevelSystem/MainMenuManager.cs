
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    private const string unlockedLevelKey = "HighestUnlockedLevel";
    private const string startingLevelKey = "StartingLevel";
    private const string gameStartedKey = "GameStarted";

    private const string gameplayScene = "joy";

    public void NewGame()
    {
        PlayerPrefs.SetInt(gameStartedKey, 1);
        PlayerPrefs.SetInt(startingLevelKey, 1);
        PlayerPrefs.Save();

        StartGameplay();
    }

    public void ContinueGame()
    {
        if (!PlayerPrefs.HasKey(gameStartedKey))
        {
            NewGame();
            return;
        }

        int unlockedLevel =
            PlayerPrefs.GetInt(unlockedLevelKey, 1);

        PlayerPrefs.SetInt(startingLevelKey, unlockedLevel);
        PlayerPrefs.Save();

        StartGameplay();
    }

    private void StartGameplay()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameplayScene);
    }

    public void QuitGame()
    {
        Debug.Log("Quitting Game");
        Application.Quit();
    }
}

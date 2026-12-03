
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MainMenuManager : MonoBehaviour
{
    private const string unlockedLevelKey = "HighestUnlockedLevel";
    private const string startingLevelKey = "StartingLevel";
    private const string gameStartedKey = "GameStarted";

    private const string gameplayScene = "joy";
    private const string levelUIScene = "levelUI";

    private bool isLoading = false;
    [Header("Audio")]
    [SerializeField] private AudioClip buttonSound;

    private void PlayButtonSound()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(buttonSound);
        }
    }

    public void NewGame()
    {
        if (isLoading)
            return;

        PlayButtonSound();

        PlayerPrefs.SetInt(gameStartedKey, 1);
        PlayerPrefs.SetInt(startingLevelKey, 1);
        PlayerPrefs.Save();

        StartCoroutine(StartGameplay());
    }

    public void ContinueGame()
    {
        if (isLoading)
            return;

        if (!PlayerPrefs.HasKey(gameStartedKey))
        {
            NewGame();
            return;
        }

        PlayButtonSound();

        int unlockedLevel = PlayerPrefs.GetInt(unlockedLevelKey, 1);

        PlayerPrefs.SetInt(startingLevelKey, unlockedLevel);
        PlayerPrefs.Save();

        StartCoroutine(StartGameplay());
    }

    private IEnumerator StartGameplay()
    {
        isLoading = true;
        Time.timeScale = 1f;

        yield return SceneManager.LoadSceneAsync(
            gameplayScene, LoadSceneMode.Additive);

        yield return SceneManager.LoadSceneAsync(
            levelUIScene, LoadSceneMode.Additive);

        SceneManager.SetActiveScene(
            SceneManager.GetSceneByName(gameplayScene));

        yield return SceneManager.UnloadSceneAsync("MainMenu");

        Debug.Log("Gameplay and Level UI loaded successfully");
    }

    public void QuitGame()
    {
        PlayButtonSound();
        Debug.Log("Quitting Game");
        Application.Quit();
    }
}

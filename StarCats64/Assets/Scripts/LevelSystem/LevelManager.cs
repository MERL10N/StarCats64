
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Reflection;
using UnityEngine.Events;

public class LevelManager : MonoBehaviour
{
    private LevelsMode levelsMode;

    [SerializeField] private GameObject levelCompletePanel;
    [SerializeField] private GameObject levelCompleteText;
    [SerializeField] private GameObject continueButton;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject gameOverText;
    [SerializeField] private GameObject retryButton;

    private bool completionShown = false;

    private const string unlockedLevelKey = "HighestUnlockedLevel";
    private const string startingLevelKey = "StartingLevel";
    private const string mainMenuScene = "MainMenu";

    public int CurrentLevel => levelsMode.CurrentLevel;
    public UnityEvent resetEnemies;

    private ReferenceManager referenceManager;

    private void Awake()
    {
        referenceManager = ReferenceManager.Instance;
        levelsMode = new LevelsMode();
        resetEnemies = new UnityEvent();
        SceneManager.activeSceneChanged += ChangedActiveScene;

        int unlockedLevel = Mathf.Clamp(
          PlayerPrefs.GetInt(unlockedLevelKey, 1), 1, 2);

        int requestedLevel = PlayerPrefs.GetInt(startingLevelKey, 1);

        int startingLevel = Mathf.Clamp(
            requestedLevel, 1, unlockedLevel);

        levelsMode.StartAtLevel(startingLevel);

        completionShown = false;
        Time.timeScale = 1f;

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);

        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        StartLevel();

        Debug.Log("Starting Level " + CurrentLevel);
    }

    private void ChangedActiveScene(Scene current, Scene next)
    {
        int unlockedLevel = Mathf.Clamp(
           PlayerPrefs.GetInt(unlockedLevelKey, 1), 1, 2);

        int requestedLevel = PlayerPrefs.GetInt(startingLevelKey, 1);

        int startingLevel = Mathf.Clamp(
            requestedLevel, 1, unlockedLevel);

        levelsMode.StartAtLevel(startingLevel);

        completionShown = false;
        Time.timeScale = 1f;

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);

        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        StartLevel();

        Debug.Log("Starting Level " + CurrentLevel);
    }

    // temporary testing methods
    [ContextMenu("Test Enemy Defeat")]
    public void TestEnemyDefeat()
    {
        EnemyDefeated();
    }

    [ContextMenu("Test Boss Defeat")]
    public void TestBossDefeat()
    {
        BossDefeated();
    }

    public void EnemyDefeated()
    {
        if (completionShown || levelsMode.IsGameComplete())
            return;

        levelsMode.EnemyDefeated();
        CheckLevelCompletion();
    }

    public void BossDefeated()
    {
        if (completionShown || levelsMode.IsGameComplete())
            return;

        levelsMode.BossDefeated();
        CheckLevelCompletion();
    }

    private void CheckLevelCompletion()
    {
        if (!levelsMode.IsLevelComplete() || completionShown)
            return;

        completionShown = true;
        Time.timeScale = 0f;

        UpdateCompletionText();

        if (continueButton != null)
            continueButton.SetActive(CurrentLevel < 2);

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(true);
            referenceManager.PauseManager.PauseGame();

        int unlockedLevel = Mathf.Min(CurrentLevel + 1, 2);

        if (unlockedLevel >
            PlayerPrefs.GetInt(unlockedLevelKey, 1))
        {
            PlayerPrefs.SetInt(unlockedLevelKey, unlockedLevel);
            PlayerPrefs.Save();
        }

        Debug.Log("Level " + CurrentLevel + " Complete!");
    }

    private void UpdateCompletionText()
    {
        if (levelCompleteText == null)
            return;

        string message = "Level " + CurrentLevel + " Complete!";

        foreach (Component component in levelCompleteText.GetComponents<Component>())
        {
            if (component == null)
                continue;

            PropertyInfo property = component.GetType().GetProperty("text");

            if (property != null &&
                property.PropertyType == typeof(string) &&
                property.CanWrite)
            {
                property.SetValue(component, message);
                break;
            }
        }
    }

    public void ContinueToNextLevel()
    {
        if (!completionShown || CurrentLevel >= 2)
            return;

        levelsMode.CompleteLevel();
        completionShown = false;

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);

        StartLevel();
    }

    public void RestartLevel()
    {
        completionShown = false;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        StartLevel();
    }

    private void StartLevel()
    {
        Time.timeScale = 1f;
        referenceManager = ReferenceManager.Instance;
        if (referenceManager != null && referenceManager.DialogueManager != null) referenceManager.DialogueManager.StartNextStory();
        if (referenceManager != null && referenceManager.HealthManager != null) referenceManager.HealthManager.SetHealth(referenceManager.HealthManager.GetMaxHealth());
        if (referenceManager != null && referenceManager.playerRocket != null) referenceManager.playerRocket.currentAmmo = 5;
        if (referenceManager != null && referenceManager.EnemySpawner != null) resetEnemies.Invoke();
        if (referenceManager != null && referenceManager.ScoreManager != null) referenceManager.ScoreManager.ResetScore();
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (levelCompletePanel != null) levelCompletePanel.SetActive(false);

        Debug.Log(levelsMode.GetObjective().GetType().Name);
        if (levelsMode.GetObjective().GetType().Name == "BossObjective")
        {
            Debug.Log("Boss started");
            if (referenceManager.EnemySpawner != null) referenceManager.EnemySpawner.SpawnBoss();
        }

        else if (referenceManager != null && referenceManager.EnemySpawner != null)
        {
            referenceManager.EnemySpawner.enabled = true;
            referenceManager.EnemySpawner.ClearAllEnemies();
        }

        if (referenceManager != null && referenceManager.PauseManager != null) referenceManager.PauseManager.ResumeGame();

    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        int unlockedLevel = Mathf.Min(CurrentLevel, 2);
        PlayerPrefs.SetInt(unlockedLevelKey, unlockedLevel);
        PlayerPrefs.Save();
        SceneManager.LoadScene(mainMenuScene);
    }

    private void UpdateGameOverText()
    {
        if (gameOverText == null)
            return;

        string message = "Level " + CurrentLevel + " Failed";

        foreach (Component component in gameOverText.GetComponents<Component>())
        {
            if (component == null)
                continue;

            PropertyInfo property = component.GetType().GetProperty("text");

            if (property != null &&
                property.PropertyType == typeof(string) &&
                property.CanWrite)
            {
                property.SetValue(component, message);
                break;
            }
        }
    }
    public void CheckGameOver()
    {
        referenceManager = ReferenceManager.Instance;
        if (referenceManager.HealthManager.GetHealth() <= 0) GameOver();
    }
    public void GameOver()
    {
        referenceManager.PauseManager.PauseGame();
        UpdateGameOverText();
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}

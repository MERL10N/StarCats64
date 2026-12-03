
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Reflection;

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
    
    private ReferenceManager referenceManager;

    private void Awake()
    {
        referenceManager = ReferenceManager.Instance;
        levelsMode = new LevelsMode();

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

        Time.timeScale = 1f;

        referenceManager = ReferenceManager.Instance;
        referenceManager.DialogueManager.StartNextStory();
        Debug.Log("Starting Level " + CurrentLevel);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuScene);
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}

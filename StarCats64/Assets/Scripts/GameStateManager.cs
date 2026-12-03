using UnityEngine;
using UnityEngine.SceneManagement;

public class GameStateManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private ReferenceManager referenceManager;
    private HealthManager playerHealthManager;
    private EnemySpawner enemySpawner;
    private PauseManager pauseManager;
    private DialogueManager dialogueManager;

    [SerializeField] GameObject GameOverScreen;
    [SerializeField] GameObject LevelWinScreen;

    public int WavesToWin = 1;
    public int currentLevel = 1;

    void Start()
    {
        referenceManager = ReferenceManager.Instance;
        playerHealthManager = referenceManager.HealthManager;
        enemySpawner = referenceManager.EnemySpawner;
        pauseManager = referenceManager.PauseManager;
        dialogueManager = referenceManager.DialogueManager;

        GameOverScreen.SetActive(false);
        LevelWinScreen.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (CheckLoseState())
        {
            GameOverScreen.SetActive(true);
            pauseManager.PauseGame();
        }

        if(CheckWinState())
        {
            LevelWinScreen.SetActive(true);
            pauseManager.PauseGame();
        }
    }
    bool CheckWinState()
    {
        return (enemySpawner.GetCurrentWave() == WavesToWin && enemySpawner.GetWaveActive());
    }

    bool CheckLoseState()
    {
        return (playerHealthManager.GetHealth() == 0);
    }

    public void LoadNextLevel(int level)
    {
        currentLevel++;
        WavesToWin++;
        dialogueManager.StartNextStory();
        pauseManager.ResumeGame();
        LevelWinScreen.SetActive(false);
    }

}

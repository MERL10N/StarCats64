using UnityEngine;

public class GameStateManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private ReferenceManager referenceManager;
    private HealthManager playerHealthManager;
    private EnemySpawner enemySpawner;
    private PauseManager pauseManager;

    [SerializeField] GameObject GameOverScreen;
    [SerializeField] GameObject LevelWinScreen;

    void Start()
    {
        referenceManager = ReferenceManager.Instance;
        playerHealthManager = referenceManager.HealthManager;
        enemySpawner = referenceManager.EnemySpawner;
        pauseManager = referenceManager.PauseManager;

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
            GameOverScreen.SetActive(true);
            pauseManager.PauseGame();
        }
    }
    bool CheckWinState()
    {
        return (enemySpawner.GetCurrentWave() == 3 && !enemySpawner.GetWaveActive());
    }

    bool CheckLoseState()
    {
        return (playerHealthManager.GetHealth() == 0);
    }

}

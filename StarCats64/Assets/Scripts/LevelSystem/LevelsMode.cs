
public class LevelsMode : GameMode
{
    private int currentLevel;
    private const int maxLevel = 2;

    private ILevelObjective currentObjective;
    private bool gameEnded;

    public int CurrentLevel => currentLevel;

    public void StartGame()
    {
        StartAtLevel(1);
    }

    public void StartAtLevel(int level)
    {
        currentLevel = level < 1 ? 1 :
                       level > maxLevel ? maxLevel : level;

        gameEnded = false;
        SetObjective();
    }

    private void SetObjective()
    {
        switch (currentLevel)
        {
            case 1:
                currentObjective = new KillObjective(10);
                break;

            case 2:
                currentObjective = new BossObjective();
                break;

            default:
                currentObjective = null;
                break;
        }
    }

    public ILevelObjective GetObjective()
    {
        return currentObjective;
    }

    public void EnemyDefeated()
    {
        if (!gameEnded && !IsLevelComplete())
        {
            currentObjective?.EnemyDefeated();
        }
    }

    public void BossDefeated()
    {
        if (!gameEnded && !IsLevelComplete())
        {
            currentObjective?.BossDefeated();
        }
    }

    public bool IsLevelComplete()
    {
        return !gameEnded &&
               currentObjective != null &&
               currentObjective.IsComplete();
    }

    public void CompleteLevel()
    {
        if (gameEnded || !IsLevelComplete())
        {
            return;
        }

        if (currentLevel < maxLevel)
        {
            currentLevel++;
            SetObjective();
        }
        else
        {
            EndGame();
        }
    }

    public void EndGame()
    {
        gameEnded = true;
    }

    public bool IsGameComplete()
    {
        return gameEnded;
    }
}

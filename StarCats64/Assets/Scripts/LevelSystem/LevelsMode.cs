
public class LevelsMode : GameMode
{
    private int currentLevel;
    private const int maxLevel = 2;

    public int CurrentLevel => currentLevel;

    public void StartGame()
    {
        currentLevel = 1;
    }

    public void CompleteLevel()
    {
        if (currentLevel < maxLevel)
        {
            currentLevel++;
        }
        else
        {
            currentLevel = maxLevel + 1;
        }
    }

    public bool IsGameComplete()
    {
        return currentLevel > maxLevel;
    }
}

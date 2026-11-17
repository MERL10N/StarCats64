
public class KillObjective : ILevelObjective
{
    private readonly int requiredKills;
    private int currentKills;

    public int CurrentKills => currentKills;

    public KillObjective(int requiredKills)
    {
        this.requiredKills = requiredKills;
        currentKills = 0;
    }

    public void EnemyDefeated()
    {
        if (!IsComplete())
        {
            currentKills++;
        }
    }

    public void BossDefeated()
    {
    }

    public bool IsComplete()
    {
        return currentKills >= requiredKills;
    }

    public void Reset()
    {
        currentKills = 0;
    }
}

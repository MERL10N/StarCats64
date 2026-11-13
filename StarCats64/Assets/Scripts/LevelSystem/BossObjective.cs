
public class BossObjective : ILevelObjective
{
    private bool bossDefeated;

    public void EnemyDefeated()
    {
    }

    public void BossDefeated()
    {
        bossDefeated = true;
    }

    public bool IsComplete()
    {
        return bossDefeated;
    }

    public void Reset()
    {
        bossDefeated = false;
    }
}

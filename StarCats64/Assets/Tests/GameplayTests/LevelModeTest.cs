
using NUnit.Framework;

public class LevelsModeTests
{
    private LevelsMode mode;

    [SetUp]
    public void Setup()
    {
        mode = new LevelsMode();
        mode.StartGame();
    }

    [Test]
    public void TestGameStartsAtLevel1()
    {
        Assert.AreEqual(1, mode.CurrentLevel);
        Assert.IsFalse(mode.IsGameComplete());
    }

    [Test]
    public void TestLevel1Requires10Kills()
    {
        for (int i = 0; i < 9; i++)
        {
            mode.EnemyDefeated();
        }

        Assert.IsFalse(mode.IsLevelComplete());

        mode.EnemyDefeated();

        Assert.IsTrue(mode.IsLevelComplete());
    }

    [Test]
    public void TestCannotSkipLevel1()
    {
        mode.CompleteLevel();

        Assert.AreEqual(1, mode.CurrentLevel);
    }

    [Test]
    public void TestLevel1Progression()
    {
        for (int i = 0; i < 10; i++)
        {
            mode.EnemyDefeated();
        }

        mode.CompleteLevel();

        Assert.AreEqual(2, mode.CurrentLevel);
        Assert.IsFalse(mode.IsLevelComplete());
    }

    [Test]
    public void TestLevel2RequiresBossDefeat()
    {
        for (int i = 0; i < 10; i++)
        {
            mode.EnemyDefeated();
        }

        mode.CompleteLevel();

        mode.EnemyDefeated();
        Assert.IsFalse(mode.IsLevelComplete());

        mode.BossDefeated();
        Assert.IsTrue(mode.IsLevelComplete());
    }

    [Test]
    public void TestCampaignCompletion()
    {
        for (int i = 0; i < 10; i++)
        {
            mode.EnemyDefeated();
        }

        mode.CompleteLevel();
        mode.BossDefeated();
        mode.CompleteLevel();

        Assert.IsTrue(mode.IsGameComplete());
    }
}

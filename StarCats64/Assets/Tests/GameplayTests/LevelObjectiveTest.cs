using NUnit.Framework;

public class LevelObjectiveTest
{
    // Kill Objective Tests

    [Test]
    public void KillObjective_InitiallyIncomplete()
    {
        KillObjective objective = new KillObjective(10);

        Assert.AreEqual(0, objective.CurrentKills);
        Assert.IsFalse(objective.IsComplete());
    }

    [TestCase(0, 0, false)]
    [TestCase(1, 1, false)]
    [TestCase(9, 9, false)]
    [TestCase(10, 10, true)]
    [TestCase(11, 10, true)]
    [TestCase(20, 10, true)]
    public void KillObjective_TracksRequiredKills(
        int kills, int expectedKills, bool expectedComplete)
    {
        // Arrange
        KillObjective objective = new KillObjective(10);

        // Act
        for (int i = 0; i < kills; i++)
        {
            objective.EnemyDefeated();
        }

        // Assert
        Assert.AreEqual(expectedKills, objective.CurrentKills);
        Assert.AreEqual(expectedComplete, objective.IsComplete());
    }

    [Test]
    public void KillObjective_BossDefeat_DoesNotCount()
    {
        KillObjective objective = new KillObjective(10);

        objective.BossDefeated();

        Assert.AreEqual(0, objective.CurrentKills);
        Assert.IsFalse(objective.IsComplete());
    }

    [TestCase(5)]
    [TestCase(10)]
    public void KillObjective_Reset_ClearsProgress(int kills)
    {
        // Arrange
        KillObjective objective = new KillObjective(10);

        for (int i = 0; i < kills; i++)
        {
            objective.EnemyDefeated();
        }

        // Act
        objective.Reset();

        // Assert
        Assert.AreEqual(0, objective.CurrentKills);
        Assert.IsFalse(objective.IsComplete());
    }

    // Boss Objective Tests

    [Test]
    public void BossObjective_InitiallyIncomplete()
    {
        ILevelObjective objective = new BossObjective();

        Assert.IsFalse(objective.IsComplete());
    }

    [TestCase(1)]
    [TestCase(10)]
    [TestCase(100)]
    public void BossObjective_RegularKills_DoNotComplete(
        int kills)
    {
        ILevelObjective objective = new BossObjective();

        for (int i = 0; i < kills; i++)
        {
            objective.EnemyDefeated();
        }

        Assert.IsFalse(objective.IsComplete());
    }

    [Test]
    public void BossObjective_BossDefeat_CompletesObjective()
    {
        ILevelObjective objective = new BossObjective();

        objective.BossDefeated();

        Assert.IsTrue(objective.IsComplete());
    }

    [Test]
    public void BossObjective_Reset_ClearsCompletion()
    {
        ILevelObjective objective = new BossObjective();
        objective.BossDefeated();

        objective.Reset();

        Assert.IsFalse(objective.IsComplete());
    }

    // Level Progression Boundary Tests

    [TestCase(-1, 1)]
    [TestCase(0, 1)]
    [TestCase(1, 1)]
    [TestCase(2, 2)]
    [TestCase(3, 2)]
    [TestCase(100, 2)]
    public void StartAtLevel_EnforcesLevelBoundaries(
        int requestedLevel, int expectedLevel)
    {
        LevelsMode mode = new LevelsMode();

        mode.StartAtLevel(requestedLevel);

        Assert.AreEqual(expectedLevel, mode.CurrentLevel);
        Assert.IsFalse(mode.IsGameComplete());
        Assert.IsFalse(mode.IsLevelComplete());
    }

    [Test]
    public void StartAtLevel2_RequiresBossDefeat()
    {
        LevelsMode mode = new LevelsMode();
        mode.StartAtLevel(2);

        mode.BossDefeated();

        Assert.IsTrue(mode.IsLevelComplete());
    }

    [Test]
    public void Level1_BossDefeat_DoesNotCompleteLevel()
    {
        LevelsMode mode = new LevelsMode();
        mode.StartGame();

        mode.BossDefeated();

        Assert.IsFalse(mode.IsLevelComplete());
    }

    [Test]
    public void Level2_CannotCompleteWithoutBossDefeat()
    {
        LevelsMode mode = new LevelsMode();
        mode.StartAtLevel(2);

        mode.CompleteLevel();

        Assert.AreEqual(2, mode.CurrentLevel);
        Assert.IsFalse(mode.IsGameComplete());
    }

    [Test]
    public void EndGame_PreventsFurtherProgression()
    {
        LevelsMode mode = new LevelsMode();
        mode.StartGame();
        mode.EndGame();

        for (int i = 0; i < 10; i++)
        {
            mode.EnemyDefeated();
        }

        mode.BossDefeated();
        mode.CompleteLevel();

        Assert.AreEqual(1, mode.CurrentLevel);
        Assert.IsTrue(mode.IsGameComplete());
        Assert.IsFalse(mode.IsLevelComplete());
    }

    [Test]
    public void StartGame_ResetsCompletedCampaign()
    {
        LevelsMode mode = new LevelsMode();
        mode.StartAtLevel(2);
        mode.BossDefeated();
        mode.CompleteLevel();

        Assert.IsTrue(mode.IsGameComplete());

        mode.StartGame();

        Assert.AreEqual(1, mode.CurrentLevel);
        Assert.IsFalse(mode.IsGameComplete());
        Assert.IsFalse(mode.IsLevelComplete());
    }
}
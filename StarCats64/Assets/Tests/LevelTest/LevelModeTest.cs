
using NUnit.Framework;

public class LevelsModeTests
{
    [Test]
    public void TestLevelProgression()
    {
        LevelsMode mode = new LevelsMode();

        mode.StartGame();

        Assert.AreEqual(1, mode.CurrentLevel);
        Assert.IsFalse(mode.IsGameComplete());

        mode.CompleteLevel();

        Assert.AreEqual(2, mode.CurrentLevel);
        Assert.IsFalse(mode.IsGameComplete());

        mode.CompleteLevel();

        Assert.IsTrue(mode.IsGameComplete());
    }
}

using NUnit.Framework;
using UnityEngine;
using System.Reflection;

public class SaveProgressTest
{
    private const string UnlockedKey = "HighestUnlockedLevel";
    private const string StartingKey = "StartingLevel";

    private GameObject managerObject;

    private bool hadUnlockedKey;
    private bool hadStartingKey;

    private int originalUnlocked;
    private int originalStarting;
    private float originalTimeScale;

    [SetUp]
    public void SetUp()
    {
        // Preserve existing save data.
        hadUnlockedKey = PlayerPrefs.HasKey(UnlockedKey);
        hadStartingKey = PlayerPrefs.HasKey(StartingKey);

        originalUnlocked = PlayerPrefs.GetInt(UnlockedKey);
        originalStarting = PlayerPrefs.GetInt(StartingKey);
        originalTimeScale = Time.timeScale;

        PlayerPrefs.DeleteKey(UnlockedKey);
        PlayerPrefs.DeleteKey(StartingKey);

        managerObject = new GameObject("TestLevelManager");
        Time.timeScale = 1f;
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(managerObject);

        // Restore existing save data.
        if (hadUnlockedKey)
            PlayerPrefs.SetInt(UnlockedKey, originalUnlocked);
        else
            PlayerPrefs.DeleteKey(UnlockedKey);

        if (hadStartingKey)
            PlayerPrefs.SetInt(StartingKey, originalStarting);
        else
            PlayerPrefs.DeleteKey(StartingKey);

        PlayerPrefs.Save();
        Time.timeScale = originalTimeScale;
    }

    // Default Save Tests

    [Test]
    public void NoSave_StartsAtLevel1()
    {
        LevelManager manager = CreateManager();

        Assert.AreEqual(1, manager.CurrentLevel);
    }

    // Saved Level Tests

    [TestCase(1, 1, 1)]
    [TestCase(1, 2, 1)]
    [TestCase(2, 1, 1)]
    [TestCase(2, 2, 2)]
    [TestCase(2, 0, 1)]
    [TestCase(2, -1, 1)]
    [TestCase(2, 3, 2)]
    [TestCase(0, 2, 1)]
    [TestCase(-1, 2, 1)]
    [TestCase(100, 100, 2)]
    public void LoadSave_EnforcesLevelBoundaries(
        int unlockedLevel,
        int startingLevel,
        int expectedLevel)
    {
        // Arrange
        PlayerPrefs.SetInt(UnlockedKey, unlockedLevel);
        PlayerPrefs.SetInt(StartingKey, startingLevel);

        // Act
        LevelManager manager = CreateManager();

        // Assert
        Assert.AreEqual(expectedLevel, manager.CurrentLevel);
    }

    // Level Unlock Tests

    [TestCase(0)]
    [TestCase(1)]
    [TestCase(9)]
    public void Level1_Incomplete_DoesNotUnlockLevel2(
        int kills)
    {
        // Arrange
        PlayerPrefs.SetInt(UnlockedKey, 1);
        LevelManager manager = CreateManager();

        // Act
        for (int i = 0; i < kills; i++)
        {
            manager.EnemyDefeated();
        }

        // Assert
        Assert.AreEqual(
            1, PlayerPrefs.GetInt(UnlockedKey));
    }

    [TestCase(10)]
    [TestCase(11)]
    [TestCase(20)]
    public void Level1_Completed_UnlocksLevel2(int kills)
    {
        // Arrange
        PlayerPrefs.SetInt(UnlockedKey, 1);
        LevelManager manager = CreateManager();

        // Act
        for (int i = 0; i < kills; i++)
        {
            manager.EnemyDefeated();
        }

        // Assert
        Assert.AreEqual(
            2, PlayerPrefs.GetInt(UnlockedKey));
    }

    [Test]
    public void StartingLevel1_PreservesUnlockedLevel2()
    {
        // Arrange
        PlayerPrefs.SetInt(UnlockedKey, 2);
        PlayerPrefs.SetInt(StartingKey, 1);

        // Act
        LevelManager manager = CreateManager();

        // Assert
        Assert.AreEqual(1, manager.CurrentLevel);
        Assert.AreEqual(
            2, PlayerPrefs.GetInt(UnlockedKey));
    }

    [Test]
    public void CompletingLevel2_DoesNotUnlockLevel3()
    {
        // Arrange
        PlayerPrefs.SetInt(UnlockedKey, 2);
        PlayerPrefs.SetInt(StartingKey, 2);

        LevelManager manager = CreateManager();

        // Act
        manager.BossDefeated();

        // Assert
        Assert.AreEqual(
            2, PlayerPrefs.GetInt(UnlockedKey));
    }

    [Test]
    public void ContinueBeforeCompletion_DoesNotAdvance()
    {
        // Arrange
        LevelManager manager = CreateManager();

        // Act
        manager.ContinueToNextLevel();

        // Assert
        Assert.AreEqual(1, manager.CurrentLevel);
    }

    [Test]
    public void ContinueAfterCompletion_AdvancesToLevel2()
    {
        // Arrange
        LevelManager manager = CreateManager();

        for (int i = 0; i < 10; i++)
        {
            manager.EnemyDefeated();
        }

        // Act
        manager.ContinueToNextLevel();

        // Assert
        Assert.AreEqual(2, manager.CurrentLevel);
        Assert.AreEqual(1f, Time.timeScale);
        Assert.AreEqual(
            2, PlayerPrefs.GetInt(UnlockedKey));
    }

    // Initialization Helper

    private LevelManager CreateManager()
    {
        LevelManager manager =
            managerObject.AddComponent<LevelManager>();

        MethodInfo awake = typeof(LevelManager).GetMethod(
            "Awake",
            BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.IsNotNull(awake);

        awake.Invoke(manager, null);

        return manager;
    }
}
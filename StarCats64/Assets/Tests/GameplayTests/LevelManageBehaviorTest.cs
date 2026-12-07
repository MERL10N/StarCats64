using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Events;

public class LevelManagerBehaviorTest
{
    private const string UnlockedLevelKey = "HighestUnlockedLevel";
    private const string StartingLevelKey = "StartingLevel";

    private GameObject managerObject;
    private GameObject rocketObject;
    private GameObject dialogueBoxObject;
    private GameObject pauseMenuObject;

    private ReferenceManager referenceManager;
    private PauseManager pauseManager;
    private HealthManager healthManager;
    private TestWeapon playerWeapon;

    private ReferenceManager originalReference;
    private bool hadUnlockedLevelKey;
    private bool hadStartingLevelKey;
    private int originalUnlockedLevel;
    private int originalStartingLevel;
    private float originalTimeScale;

    [SetUp]
    public void SetUp()
    {
        hadUnlockedLevelKey =
            PlayerPrefs.HasKey(UnlockedLevelKey);

        hadStartingLevelKey =
            PlayerPrefs.HasKey(StartingLevelKey);

        originalUnlockedLevel =
            PlayerPrefs.GetInt(UnlockedLevelKey);

        originalStartingLevel =
            PlayerPrefs.GetInt(StartingLevelKey);

        originalTimeScale = Time.timeScale;
        originalReference = ReferenceManager.Instance;

        PlayerPrefs.DeleteKey(UnlockedLevelKey);
        PlayerPrefs.DeleteKey(StartingLevelKey);
        Time.timeScale = 1f;

        managerObject = new GameObject("TestLevelManager");
        managerObject.SetActive(false);

        referenceManager =
            managerObject.AddComponent<ReferenceManager>();

        pauseManager =
            managerObject.AddComponent<PauseManager>();

        DialogueManager dialogueManager =
            managerObject.AddComponent<DialogueManager>();

        healthManager =
            managerObject.AddComponent<HealthManager>();

        rocketObject = CreateChildObject("TestRocket");
        playerWeapon = rocketObject.AddComponent<TestWeapon>();

        dialogueBoxObject =
            CreateChildObject("TestDialogueBox");

        pauseMenuObject =
            CreateChildObject("TestPauseMenu");

        pauseManager.rocket = rocketObject;
        pauseManager.pauseMenu = pauseMenuObject;
        pauseManager.pausedEvent = new UnityEvent();
        pauseManager.resumedEvent = new UnityEvent();

        SetPrivateField(
            pauseManager,
            "DialogueBox",
            dialogueBoxObject);

        healthManager.SetMaxHealth(50);
        healthManager.SetHealth(50);

        dialogueManager.dialogueAssetList =
            new TextAsset[0];

        SetPrivateField(
            dialogueManager,
            "referenceManager",
            referenceManager);

        referenceManager.PauseManager = pauseManager;
        referenceManager.DialogueManager = dialogueManager;
        referenceManager.HealthManager = healthManager;
        referenceManager.playerRocket = playerWeapon;

        SetReferenceInstance(referenceManager);
    }

    [TearDown]
    public void TearDown()
    {
        if (managerObject != null)
        {
            Object.DestroyImmediate(managerObject);
        }

        if (hadUnlockedLevelKey)
        {
            PlayerPrefs.SetInt(
                UnlockedLevelKey,
                originalUnlockedLevel);
        }
        else
        {
            PlayerPrefs.DeleteKey(UnlockedLevelKey);
        }

        if (hadStartingLevelKey)
        {
            PlayerPrefs.SetInt(
                StartingLevelKey,
                originalStartingLevel);
        }
        else
        {
            PlayerPrefs.DeleteKey(StartingLevelKey);
        }

        PlayerPrefs.Save();
        SetReferenceInstance(originalReference);
        Time.timeScale = originalTimeScale;
    }

    [Test]
    public void Level1Completion_ShowsPanelUnlocksLevel2AndPauses()
    {
        // Arrange
        PlayerPrefs.SetInt(UnlockedLevelKey, 1);

        GameObject completionPanel =
            CreateChildObject("TestCompletionPanel");

        completionPanel.SetActive(false);

        GameObject continueButton =
            CreateChildObject("TestContinueButton");

        LevelManager manager = CreateManager();

        SetPrivateField(
            manager,
            "levelCompletePanel",
            completionPanel);

        SetPrivateField(
            manager,
            "continueButton",
            continueButton);

        // Act
        for (int i = 0; i < 10; i++)
        {
            manager.EnemyDefeated();
        }

        // Assert
        Assert.IsTrue(completionPanel.activeSelf);
        Assert.IsTrue(continueButton.activeSelf);
        Assert.AreEqual(2, PlayerPrefs.GetInt(UnlockedLevelKey));
        Assert.AreEqual(0f, Time.timeScale);
    }

    [Test]
    public void Level2BossDefeat_ShowsPanelAndHidesContinueButton()
    {
        // Arrange
        PlayerPrefs.SetInt(UnlockedLevelKey, 2);
        PlayerPrefs.SetInt(StartingLevelKey, 2);

        GameObject completionPanel =
            CreateChildObject("TestCompletionPanel");

        completionPanel.SetActive(false);

        GameObject continueButton =
            CreateChildObject("TestContinueButton");

        LevelManager manager = CreateManager();

        SetPrivateField(
            manager,
            "levelCompletePanel",
            completionPanel);

        SetPrivateField(
            manager,
            "continueButton",
            continueButton);

        // Act
        manager.BossDefeated();

        // Assert
        Assert.AreEqual(2, manager.CurrentLevel);
        Assert.IsTrue(completionPanel.activeSelf);
        Assert.IsFalse(continueButton.activeSelf);
        Assert.AreEqual(0f, Time.timeScale);
    }

    [Test]
    public void ContinueToNextLevel_AfterFinalBossDoesNotAdvance()
    {
        // Arrange
        PlayerPrefs.SetInt(UnlockedLevelKey, 2);
        PlayerPrefs.SetInt(StartingLevelKey, 2);

        GameObject completionPanel =
            CreateChildObject("TestCompletionPanel");

        completionPanel.SetActive(false);

        LevelManager manager = CreateManager();

        SetPrivateField(
            manager,
            "levelCompletePanel",
            completionPanel);

        manager.BossDefeated();

        // Act
        manager.ContinueToNextLevel();

        // Assert
        Assert.AreEqual(2, manager.CurrentLevel);
        Assert.IsTrue(completionPanel.activeSelf);
        Assert.AreEqual(0f, Time.timeScale);
    }

    [Test]
    public void RestartLevel_RestoresHealthAndWeaponAmmo()
    {
        // Arrange
        LevelManager manager = CreateManager();

        healthManager.SetHealth(10);
        playerWeapon.currentAmmo = 0;
        Time.timeScale = 0f;

        // Act
        manager.RestartLevel();

        // Assert
        Assert.AreEqual(50, healthManager.GetHealth());
        Assert.AreEqual(5, playerWeapon.currentAmmo);
        Assert.AreEqual(1f, Time.timeScale);
    }

    [Test]
    public void GameOver_ShowsGameOverPanelAndPauses()
    {
        // Arrange
        GameObject gameOverPanel =
            CreateChildObject("TestGameOverPanel");

        gameOverPanel.SetActive(false);

        LevelManager manager = CreateManager();

        SetPrivateField(
            manager,
            "gameOverPanel",
            gameOverPanel);

        // Act
        manager.GameOver();

        // Assert
        Assert.IsTrue(gameOverPanel.activeSelf);
        Assert.AreEqual(0f, Time.timeScale);
    }

    private LevelManager CreateManager()
    {
        LevelManager manager =
            managerObject.AddComponent<LevelManager>();

        referenceManager.LevelManager = manager;

        InvokePrivateMethod(manager, "Awake");

        return manager;
    }

    private GameObject CreateChildObject(string name)
    {
        GameObject child = new GameObject(name);
        child.transform.SetParent(managerObject.transform);
        return child;
    }

    private void SetPrivateField(
        object target,
        string name,
        object value)
    {
        FieldInfo field = target.GetType().GetField(
            name,
            BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.IsNotNull(field, "Missing field: " + name);
        field.SetValue(target, value);
    }

    private void InvokePrivateMethod(
        object target,
        string name)
    {
        MethodInfo method = target.GetType().GetMethod(
            name,
            BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.IsNotNull(method, "Missing method: " + name);
        method.Invoke(target, null);
    }

    private void SetReferenceInstance(
        ReferenceManager instance)
    {
        PropertyInfo property =
            typeof(ReferenceManager).GetProperty(
                "Instance",
                BindingFlags.Static | BindingFlags.Public);

        Assert.IsNotNull(property, "Missing property: Instance");
        property.SetValue(null, instance);
    }
}
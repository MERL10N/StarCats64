using NUnit.Framework;
using UnityEngine;
using UnityEngine.Events;
using System.Reflection;

public class PauseManagerTest
{
    private GameObject managerObject;
    private GameObject pauseMenu;
    private GameObject rocket;
    private GameObject dialogueBox;

    private PauseManager pauseManager;
    private float originalTimeScale;

    [SetUp]
    public void SetUp()
    {
        originalTimeScale = Time.timeScale;

        managerObject = new GameObject("TestPauseManager");
        pauseMenu = new GameObject("TestPauseMenu");
        rocket = new GameObject("TestRocket");
        dialogueBox = new GameObject("TestDialogueBox");

        pauseManager =
            managerObject.AddComponent<PauseManager>();

        pauseManager.pauseMenu = pauseMenu;
        pauseManager.rocket = rocket;

        pauseManager.pausedEvent = new UnityEvent();
        pauseManager.resumedEvent = new UnityEvent();

        FieldInfo dialogueField =
            typeof(PauseManager).GetField(
                "DialogueBox",
                BindingFlags.Instance |
                BindingFlags.NonPublic);

        Assert.IsNotNull(dialogueField);

        dialogueField.SetValue(pauseManager, dialogueBox);

        Time.timeScale = 1f;
        pauseMenu.SetActive(false);
        rocket.SetActive(true);
        dialogueBox.SetActive(true);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(managerObject);
        Object.DestroyImmediate(pauseMenu);
        Object.DestroyImmediate(rocket);
        Object.DestroyImmediate(dialogueBox);

        Time.timeScale = originalTimeScale;
    }

    // Pause Tests

    [Test]
    public void PauseGame_FreezesTime()
    {
        pauseManager.PauseGame();

        Assert.AreEqual(0f, Time.timeScale);
    }

    [Test]
    public void PauseGame_DoesNotChangeMenuVisibility()
    {
        // Arrange
        pauseMenu.SetActive(false);

        // Act
        pauseManager.PauseGame();

        // Assert
        Assert.IsFalse(pauseMenu.activeSelf);
    }

    [Test]
    public void PauseGame_DeactivatesRocket()
    {
        pauseManager.PauseGame();

        Assert.IsFalse(rocket.activeSelf);
    }

    [Test]
    public void PauseGame_HidesDialogueBox()
    {
        pauseManager.PauseGame();

        Assert.IsFalse(dialogueBox.activeSelf);
    }

    // Resume Tests

    [Test]
    public void ResumeGame_RestoresTime()
    {
        // Arrange
        pauseManager.PauseGame();

        // Act
        pauseManager.ResumeGame();

        // Assert
        Assert.AreEqual(1f, Time.timeScale);
    }

    [Test]
    public void ResumeGame_DoesNotChangeMenuVisibility()
    {
        // Arrange
        pauseManager.PauseGame();
        pauseMenu.SetActive(true);

        // Act
        pauseManager.ResumeGame();

        // Assert
        Assert.IsTrue(pauseMenu.activeSelf);
    }

    [Test]
    public void ResumeGame_ReactivatesRocket()
    {
        pauseManager.PauseGame();
        pauseManager.ResumeGame();

        Assert.IsTrue(rocket.activeSelf);
    }

    // Observer / Event Tests

    [Test]
    public void PauseGame_InvokesPauseEvent()
    {
        // Arrange
        int eventCount = 0;

        pauseManager.pausedEvent.AddListener(
            () => eventCount++);

        // Act
        pauseManager.PauseGame();

        // Assert
        Assert.AreEqual(1, eventCount);
    }

    [Test]
    public void ResumeGame_InvokesResumeEvent()
    {
        // Arrange
        int eventCount = 0;

        pauseManager.resumedEvent.AddListener(
            () => eventCount++);

        pauseManager.PauseGame();

        // Act
        pauseManager.ResumeGame();

        // Assert
        Assert.AreEqual(1, eventCount);
    }

    [Test]
    public void PauseGame_DoesNotInvokeResumeEvent()
    {
        int eventCount = 0;

        pauseManager.resumedEvent.AddListener(
            () => eventCount++);

        pauseManager.PauseGame();

        Assert.AreEqual(0, eventCount);
    }

    [Test]
    public void ResumeGame_DoesNotInvokePauseEvent()
    {
        int eventCount = 0;

        pauseManager.pausedEvent.AddListener(
            () => eventCount++);

        pauseManager.ResumeGame();

        Assert.AreEqual(0, eventCount);
    }

    // State Transition Tests

    [TestCase(1)]
    [TestCase(3)]
    [TestCase(10)]
    public void PauseResume_MultipleCycles_RemainConsistent(
        int cycles)
    {
        for (int i = 0; i < cycles; i++)
        {
            pauseManager.PauseGame();

            Assert.AreEqual(0f, Time.timeScale);
            Assert.IsFalse(pauseMenu.activeSelf);
            Assert.IsFalse(rocket.activeSelf);

            pauseManager.ResumeGame();

            Assert.AreEqual(1f, Time.timeScale);
            Assert.IsFalse(pauseMenu.activeSelf);
            Assert.IsTrue(rocket.activeSelf);
        }
    }

    // Lifecycle Test

    [Test]
    public void OnDisable_RestoresTimeScale()
    {
        // Arrange
        pauseManager.PauseGame();

        MethodInfo onDisable =
            typeof(PauseManager).GetMethod(
                "OnDisable",
                BindingFlags.Instance |
                BindingFlags.NonPublic);

        Assert.IsNotNull(onDisable);

        // Act
        onDisable.Invoke(pauseManager, null);

        // Assert
        Assert.AreEqual(1f, Time.timeScale);
    }
}
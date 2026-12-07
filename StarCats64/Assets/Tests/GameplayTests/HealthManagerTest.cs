using NUnit.Framework;
using UnityEngine;
using UnityEngine.Events;
using System.Reflection;

public class HealthManagerTest
{
    private GameObject player;
    private GameObject dependencies;

    private HealthManager healthManager;
    private ReferenceManager originalReference;
    private float originalTimeScale;

    [SetUp]
    public void SetUp()
    {
        originalTimeScale = Time.timeScale;
        originalReference = ReferenceManager.Instance;

        player = new GameObject("TestPlayer");
        healthManager = player.AddComponent<HealthManager>();

        healthManager.SetMaxHealth(50);
        healthManager.SetHealth(50);

        // Create required dependencies.

        dependencies = new GameObject("TestDependencies");
        dependencies.SetActive(false);

        ReferenceManager referenceManager =
            dependencies.AddComponent<ReferenceManager>();

        LevelManager levelManager =
            dependencies.AddComponent<LevelManager>();

        PauseManager pauseManager =
            dependencies.AddComponent<PauseManager>();

        GameObject rocket = new GameObject("TestRocket");
        rocket.transform.SetParent(dependencies.transform);

        GameObject dialogueBox = new GameObject("TestDialogue");
        dialogueBox.transform.SetParent(dependencies.transform);

        pauseManager.rocket = rocket;
        pauseManager.pausedEvent = new UnityEvent();
        pauseManager.resumedEvent = new UnityEvent();

        SetPrivateField(
            pauseManager, "DialogueBox", dialogueBox);

        referenceManager.HealthManager = healthManager;
        referenceManager.LevelManager = levelManager;
        referenceManager.PauseManager = pauseManager;

        SetReferenceInstance(referenceManager);

        // Initialize level manager.

        MethodInfo awake = typeof(LevelManager).GetMethod(
            "Awake",
            BindingFlags.Instance |
            BindingFlags.NonPublic);

        Assert.IsNotNull(awake);
        awake.Invoke(levelManager, null);

        // Supply the health manager's dependency.

        SetPrivateField(
            healthManager,
            "referenceManager",
            referenceManager);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(player);
        Object.DestroyImmediate(dependencies);

        SetReferenceInstance(originalReference);

        Time.timeScale = originalTimeScale;
    }

    // Damage Tests

    [TestCase(10, 40)]
    [TestCase(49, 1)]
    [TestCase(50, 0)]
    [TestCase(0, 50)]
    public void TakeDamage_UpdatesHealth(
        int damage, int expectedHealth)
    {
        // Act
        healthManager.TakeDamage(damage);

        // Assert
        Assert.AreEqual(
            expectedHealth, healthManager.GetHealth());
    }

    [TestCase(51)]
    [TestCase(60)]
    public void TakeDamage_ExcessDamage_LeavesNoHealth(
        int damage)
    {
        // Act
        healthManager.TakeDamage(damage);

        // Assert
        Assert.IsFalse(healthManager.HasHealth());
    }

    // Healing Tests

    [TestCase(10, 40)]
    [TestCase(19, 49)]
    [TestCase(20, 50)]
    [TestCase(21, 50)]
    [TestCase(30, 50)]
    [TestCase(0, 30)]
    public void RestoreHealth_UpdatesHealth(
        int amount, int expectedHealth)
    {
        // Arrange
        healthManager.SetHealth(30);

        // Act
        healthManager.RestoreHealth(amount);

        // Assert
        Assert.AreEqual(
            expectedHealth, healthManager.GetHealth());
    }

    // Health Status Tests

    [TestCase(50, true)]
    [TestCase(1, true)]
    [TestCase(0, false)]
    public void HasHealth_ReturnsCorrectStatus(
        int health, bool expectedStatus)
    {
        // Arrange
        healthManager.SetHealth(health);

        // Act
        bool result = healthManager.HasHealth();

        // Assert
        Assert.AreEqual(expectedStatus, result);
    }

    // Set Health Tests

    [TestCase(25, 25)]
    [TestCase(0, 0)]
    [TestCase(1, 1)]
    [TestCase(-1, 0)]
    [TestCase(-10, 0)]
    [TestCase(49, 49)]
    [TestCase(50, 50)]
    [TestCase(51, 50)]
    [TestCase(60, 50)]
    public void SetHealth_EnforcesHealthBoundaries(
        int amount, int expectedHealth)
    {
        // Act
        healthManager.SetHealth(amount);

        // Assert
        Assert.AreEqual(
            expectedHealth, healthManager.GetHealth());
    }

    // Get Health Test

    [Test]
    public void GetHealth_ReturnsCurrentHealth()
    {
        // Arrange
        healthManager.SetHealth(30);

        // Act
        int result = healthManager.GetHealth();

        // Assert
        Assert.AreEqual(30, result);
    }

    // Maximum Health Test

    [Test]
    public void SetMaxHealth_UpdatesMaximumHealth()
    {
        // Act
        healthManager.SetMaxHealth(100);

        // Assert
        Assert.AreEqual(
            100, healthManager.GetMaxHealth());
    }

    // Reflection Helpers

    private void SetPrivateField(
        object target, string name, object value)
    {
        FieldInfo field = target.GetType().GetField(
            name,
            BindingFlags.Instance |
            BindingFlags.NonPublic);

        Assert.IsNotNull(field, "Missing field: " + name);

        field.SetValue(target, value);
    }

    private void SetReferenceInstance(
        ReferenceManager instance)
    {
        PropertyInfo property =
            typeof(ReferenceManager).GetProperty(
                "Instance",
                BindingFlags.Static |
                BindingFlags.Public);

        Assert.IsNotNull(property);

        property.SetValue(null, instance);
    }
}
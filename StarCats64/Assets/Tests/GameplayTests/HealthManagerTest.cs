using NUnit.Framework;
using UnityEngine;

public class HealthManagerTest
{
    private GameObject player;
    private HealthManager healthManager;

    [SetUp]
    public void SetUp()
    {
        player = new GameObject("TestPlayer");
        healthManager = player.AddComponent<HealthManager>();

        healthManager.SetMaxHealth(50);
        healthManager.SetHealth(50);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(player);
    }

    // Damage Tests

    [TestCase(10, 40)]
    [TestCase(49, 1)]
    [TestCase(50, 0)]
    [TestCase(51, 0)]
    [TestCase(60, 0)]
    [TestCase(0, 50)]
    public void TakeDamage_UpdatesHealth(
        int damage, int expectedHealth)
    {
        // Act
        healthManager.TakeDamage(damage);

        // Assert
        Assert.AreEqual(expectedHealth, healthManager.GetHealth());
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
        Assert.AreEqual(expectedHealth, healthManager.GetHealth());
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
        Assert.AreEqual(expectedHealth, healthManager.GetHealth());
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
        Assert.AreEqual(100, healthManager.GetHealth());
    }
}
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using System.Reflection;

public class HealthBarTest
{
    private GameObject playerObject;
    private GameObject barObject;
    private GameObject fillObject;

    private HealthManager healthManager;
    private HealthBarUI healthBar;
    private Image healthFill;

    [SetUp]
    public void SetUp()
    {
        playerObject = new GameObject("TestPlayer");
        barObject = new GameObject("TestHealthBar");
        fillObject = new GameObject(
            "TestHealthFill", typeof(RectTransform));

        healthManager =
            playerObject.AddComponent<HealthManager>();

        healthBar =
            barObject.AddComponent<HealthBarUI>();

        healthFill =
            fillObject.AddComponent<Image>();

        healthFill.type = Image.Type.Filled;

        healthBar.playerHealth = healthManager;
        healthBar.healthFill = healthFill;

        healthManager.SetMaxHealth(50);
        healthManager.SetHealth(50);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(barObject);
        Object.DestroyImmediate(fillObject);
        Object.DestroyImmediate(playerObject);
    }

    // Health Fill Tests

    [TestCase(50, 50, 1f)]
    [TestCase(49, 50, 0.98f)]
    [TestCase(25, 50, 0.5f)]
    [TestCase(10, 50, 0.2f)]
    [TestCase(1, 50, 0.02f)]
    [TestCase(0, 50, 0f)]
    [TestCase(75, 100, 0.75f)]
    [TestCase(0, 0, 0f)]
    [TestCase(0, -1, 0f)]
    public void Update_DisplaysCorrectHealthPercentage(
        int currentHealth,
        int maxHealth,
        float expectedFill)
    {
        // Arrange
        healthManager.SetMaxHealth(maxHealth);
        healthManager.SetHealth(currentHealth);

        // Act
        InvokeMethod("Update");

        // Assert
        Assert.AreEqual(
            expectedFill,
            healthFill.fillAmount,
            0.0001f);
    }

    // Damage and Healing Tests

    [Test]
    public void TakingDamage_DecreasesHealthFill()
    {
        // Arrange
        InvokeMethod("Update");

        // Act
        healthManager.TakeDamage(20);
        InvokeMethod("Update");

        // Assert
        Assert.AreEqual(
            0.6f, healthFill.fillAmount, 0.0001f);
    }

    [Test]
    public void RestoringHealth_IncreasesHealthFill()
    {
        // Arrange
        healthManager.SetHealth(20);
        InvokeMethod("Update");

        // Act
        healthManager.RestoreHealth(10);
        InvokeMethod("Update");

        // Assert
        Assert.AreEqual(
            0.6f, healthFill.fillAmount, 0.0001f);
    }

    [Test]
    public void ZeroHealth_EmptiesHealthBar()
    {
        // Arrange
        InvokeMethod("Update");

        Assert.AreEqual(1f, healthFill.fillAmount);

        // Act
        healthManager.SetHealth(0);
        InvokeMethod("Update");

        // Assert
        Assert.AreEqual(0f, healthFill.fillAmount);
    }

    [Test]
    public void ExcessHealing_FillsHealthBar()
    {
        // Arrange
        healthManager.SetHealth(40);

        // Act
        healthManager.RestoreHealth(100);
        InvokeMethod("Update");

        // Assert
        Assert.AreEqual(1f, healthFill.fillAmount);
    }

    // Missing Dependency Tests

    [Test]
    public void Update_WithoutHealthManager_DoesNotThrow()
    {
        // Arrange
        healthBar.playerHealth = null;
        healthFill.fillAmount = 0.5f;

        // Act and Assert
        Assert.DoesNotThrow(
            () => InvokeMethod("Update"));

        Assert.AreEqual(0.5f, healthFill.fillAmount);
    }

    [Test]
    public void Update_WithoutHealthFill_DoesNotThrow()
    {
        // Arrange
        healthBar.healthFill = null;

        // Act and Assert
        Assert.DoesNotThrow(
            () => InvokeMethod("Update"));
    }

    [Test]
    public void Update_WithoutBothReferences_DoesNotThrow()
    {
        healthBar.playerHealth = null;
        healthBar.healthFill = null;

        Assert.DoesNotThrow(
            () => InvokeMethod("Update"));
    }

    // Pause and Resume Tests

    [Test]
    public void OnPauseTriggered_HidesHealthBar()
    {
        // Arrange
        healthFill.enabled = true;

        // Act
        InvokeMethod("OnPauseTriggered");

        // Assert
        Assert.IsFalse(healthFill.enabled);
    }

    [Test]
    public void OnResumeTriggered_ShowsHealthBar()
    {
        // Arrange
        healthFill.enabled = false;

        // Act
        InvokeMethod("OnResumeTriggered");

        // Assert
        Assert.IsTrue(healthFill.enabled);
    }

    [Test]
    public void PauseResume_PreservesHealthFill()
    {
        // Arrange
        healthManager.SetHealth(25);
        InvokeMethod("Update");

        // Act
        InvokeMethod("OnPauseTriggered");
        InvokeMethod("OnResumeTriggered");

        // Assert
        Assert.IsTrue(healthFill.enabled);
        Assert.AreEqual(0.5f, healthFill.fillAmount);
    }

    // Reflection Helper

    private void InvokeMethod(string methodName)
    {
        MethodInfo method = typeof(HealthBarUI).GetMethod(
            methodName,
            BindingFlags.Instance |
            BindingFlags.NonPublic);

        Assert.IsNotNull(method);

        method.Invoke(healthBar, null);
    }
}
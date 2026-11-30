using NUnit.Framework;
using UnityEngine;
using System.Reflection;

public class BoostTest
{
    private GameObject player;
    private GameObject boostObject;
    private GameObject bulletObject;

    private HealthManager healthManager;
    private ShipMovement shipMovement;
    private PlayerProjectile projectile;

    [SetUp]
    public void SetUp()
    {
        player = new GameObject("TestPlayer");
        boostObject = new GameObject("TestBoost");
        bulletObject = new GameObject("TestBullet");

        healthManager = player.AddComponent<HealthManager>();
        shipMovement = player.AddComponent<ShipMovement>();
        projectile = bulletObject.AddComponent<PlayerProjectile>();

        healthManager.SetMaxHealth(50);
        healthManager.SetHealth(50);
        shipMovement.SetSpeed(3f);

        SetPrivateField(projectile, "damage", 10);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(boostObject);
        Object.DestroyImmediate(bulletObject);
        Object.DestroyImmediate(player);
    }

    // Health Boost Tests

    [TestCase(0, 10)]
    [TestCase(30, 40)]
    [TestCase(39, 49)]
    [TestCase(40, 50)]
    [TestCase(41, 50)]
    [TestCase(45, 50)]
    [TestCase(50, 50)]
    public void HealthBoost_RestoresHealth(
        int initialHealth, int expectedHealth)
    {
        // Arrange
        healthManager.SetHealth(initialHealth);

        Boost boost = boostObject.AddComponent<HealthBoost>();
        SetPrivateField(boost, "ship", healthManager);

        // Act
        boost.Trigger();

        // Assert
        Assert.AreEqual(expectedHealth, healthManager.GetHealth());
    }

    [Test]
    public void HealthBoost_MultipleBoosts_CapsAtMaxHealth()
    {
        // Arrange
        healthManager.SetHealth(25);

        Boost boost = boostObject.AddComponent<HealthBoost>();
        SetPrivateField(boost, "ship", healthManager);

        // Act
        boost.Trigger();
        boost.Trigger();
        boost.Trigger();

        // Assert
        Assert.AreEqual(50, healthManager.GetHealth());
    }

    // Speed Boost Tests

    [TestCase(0f, 0.3f)]
    [TestCase(3f, 3.3f)]
    [TestCase(5f, 5.3f)]
    public void SpeedBoost_IncreasesSpeed(
        float initialSpeed, float expectedSpeed)
    {
        // Arrange
        shipMovement.SetSpeed(initialSpeed);

        Boost boost = boostObject.AddComponent<SpeedBoost>();
        SetPrivateField(boost, "ship", shipMovement);

        // Act
        boost.Trigger();

        // Assert
        Assert.AreEqual(
            expectedSpeed, shipMovement.GetSpeed(), 0.0001f);
    }

    [Test]
    public void SpeedBoost_MultipleBoosts_IncreasesSpeed()
    {
        // Arrange
        Boost boost = boostObject.AddComponent<SpeedBoost>();
        SetPrivateField(boost, "ship", shipMovement);

        // Act
        boost.Trigger();
        boost.Trigger();
        boost.Trigger();

        // Assert
        Assert.AreEqual(3.9f, shipMovement.GetSpeed(), 0.0001f);
    }

    // Damage Boost Tests

    [TestCase(0, 2)]
    [TestCase(10, 12)]
    [TestCase(20, 22)]
    public void DamageBoost_IncreasesDamage(
        int initialDamage, int expectedDamage)
    {
        // Arrange
        SetPrivateField(projectile, "damage", initialDamage);

        Boost boost = boostObject.AddComponent<DamageBoost>();
        SetPrivateField(boost, "bullet", projectile);

        // Act
        boost.Trigger();

        // Assert
        Assert.AreEqual(
            expectedDamage, GetPrivateField(projectile, "damage"));
    }

    [Test]
    public void DamageBoost_MultipleBoosts_IncreasesDamage()
    {
        // Arrange
        Boost boost = boostObject.AddComponent<DamageBoost>();
        SetPrivateField(boost, "bullet", projectile);

        // Act
        boost.Trigger();
        boost.Trigger();
        boost.Trigger();

        // Assert
        Assert.AreEqual(16, GetPrivateField(projectile, "damage"));
    }

    // Missing Dependency Tests

    [Test]
    public void HealthBoost_MissingTarget_DoesNotThrow()
    {
        Boost boost = boostObject.AddComponent<HealthBoost>();

        Assert.DoesNotThrow(() => boost.Trigger());
    }

    [Test]
    public void SpeedBoost_MissingTarget_DoesNotThrow()
    {
        Boost boost = boostObject.AddComponent<SpeedBoost>();

        Assert.DoesNotThrow(() => boost.Trigger());
    }

    [Test]
    public void DamageBoost_MissingTarget_DoesNotThrow()
    {
        Boost boost = boostObject.AddComponent<DamageBoost>();

        Assert.DoesNotThrow(() => boost.Trigger());
    }

    // Reflection Helpers

    private void SetPrivateField(
        object target, string fieldName, object value)
    {
        FieldInfo field = target.GetType().GetField(
            fieldName,
            BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.IsNotNull(field, "Missing field: " + fieldName);

        field.SetValue(target, value);
    }

    private object GetPrivateField(
        object target, string fieldName)
    {
        FieldInfo field = target.GetType().GetField(
            fieldName,
            BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.IsNotNull(field, "Missing field: " + fieldName);

        return field.GetValue(target);
    }
}
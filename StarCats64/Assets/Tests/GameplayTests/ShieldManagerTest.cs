using NUnit.Framework;
using UnityEngine;

public class ShieldManagerTest
{
    private GameObject shieldObject;
    private ShieldManager shieldManager;

    [SetUp]
    public void SetUp()
    {
        shieldObject = new GameObject("TestShield");
        shieldManager = shieldObject.AddComponent<ShieldManager>();
        shieldManager.SetMaxShield(50);
    }

    [TearDown]
    public void TearDown()
    {
        if (shieldObject != null)
        {
            Object.DestroyImmediate(shieldObject);
        }
    }

    [Test]
    public void SetShield_ClampsValueToMaximum()
    {
        // Act
        shieldManager.SetShield(75);

        // Assert
        Assert.AreEqual(50, shieldManager.GetShield());
        Assert.IsTrue(shieldManager.HasShield());
    }

    [Test]
    public void SetShield_ClampsNegativeValueToZero()
    {
        // Act
        shieldManager.SetShield(-5);

        // Assert
        Assert.AreEqual(0, shieldManager.GetShield());
        Assert.IsFalse(shieldManager.HasShield());
    }

    [Test]
    public void TakeDamage_ReducesShield()
    {
        // Arrange
        shieldManager.SetShield(20);

        // Act
        shieldManager.TakeDamage(7);

        // Assert
        Assert.AreEqual(13, shieldManager.GetShield());
        Assert.IsTrue(shieldManager.HasShield());
    }

    [Test]
    public void TakeDamage_ClampsShieldAtZero()
    {
        // Arrange
        shieldManager.SetShield(3);

        // Act
        shieldManager.TakeDamage(5);

        // Assert
        Assert.AreEqual(0, shieldManager.GetShield());
        Assert.IsFalse(shieldManager.HasShield());
    }
}
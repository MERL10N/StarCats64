using NUnit.Framework;
using UnityEngine;

public class ShipMovementTest
{
    private GameObject player;
    private ShipMovement shipMovement;

    [SetUp]
    public void SetUp()
    {
        player = new GameObject("TestPlayer");
        shipMovement = player.AddComponent<ShipMovement>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(player);
    }

    // Default Speed Test

    [Test]
    public void GetSpeed_ReturnsDefaultSpeed()
    {
        Assert.AreEqual(3f, shipMovement.GetSpeed());
    }

    // Set Speed Tests

    [TestCase(0f)]
    [TestCase(0.5f)]
    [TestCase(3f)]
    [TestCase(5f)]
    [TestCase(10f)]
    public void SetSpeed_UpdatesSpeed(float speed)
    {
        // Act
        shipMovement.SetSpeed(speed);

        // Assert
        Assert.AreEqual(speed, shipMovement.GetSpeed(), 0.0001f);
    }

    // Change Speed Tests

    [TestCase(2f, 5f)]
    [TestCase(-2f, 1f)]
    [TestCase(-3f, 0f)]
    [TestCase(0f, 3f)]
    [TestCase(0.3f, 3.3f)]
    public void ChangeSpeed_UpdatesCurrentSpeed(
        float change, float expectedSpeed)
    {
        // Arrange
        shipMovement.SetSpeed(3f);

        // Act
        shipMovement.ChangeSpeed(change);

        // Assert
        Assert.AreEqual(
            expectedSpeed, shipMovement.GetSpeed(), 0.0001f);
    }

    [Test]
    public void ChangeSpeed_MultipleChanges_AreCumulative()
    {
        // Arrange
        shipMovement.SetSpeed(3f);

        // Act
        shipMovement.ChangeSpeed(2f);
        shipMovement.ChangeSpeed(-1f);
        shipMovement.ChangeSpeed(0.5f);

        // Assert
        Assert.AreEqual(4.5f, shipMovement.GetSpeed(), 0.0001f);
    }

    [Test]
    public void SetSpeed_OverridesPreviousSpeedChanges()
    {
        // Arrange
        shipMovement.ChangeSpeed(2f);

        // Act
        shipMovement.SetSpeed(4f);

        // Assert
        Assert.AreEqual(4f, shipMovement.GetSpeed());
    }
}
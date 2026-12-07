using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public class EnemyRocketTest
{
    private GameObject rocketObject;
    private EnemyRocket rocket;

    [SetUp]
    public void SetUp()
    {
        rocketObject = new GameObject("TestEnemyRocket");
        rocket = rocketObject.AddComponent<EnemyRocket>();
    }

    [TearDown]
    public void TearDown()
    {
        if (rocketObject != null)
        {
            Object.DestroyImmediate(rocketObject);
        }
    }

    [Test]
    public void Explode_WithoutPool_DeactivatesRocket()
    {
        // Act
        rocket.Explode();

        // Assert
        Assert.IsFalse(rocketObject.activeSelf);
    }

    [Test]
    public void OnTriggerEnter2D_HittingPlayerDealsDamageAndDeactivatesRocket()
    {
        // Arrange
        GameObject player = new GameObject("TestPlayer");
        player.tag = "Player";

        HealthManager health = player.AddComponent<HealthManager>();
        health.SetMaxHealth(300);
        health.SetHealth(300);

        Collider2D playerCollider = player.AddComponent<BoxCollider2D>();

        // Act
        InvokeTrigger(playerCollider);

        // Assert
        Assert.AreEqual(200, health.GetHealth());
        Assert.IsFalse(rocketObject.activeSelf);

        Object.DestroyImmediate(player);
    }

    [Test]
    public void OnTriggerEnter2D_HittingNonPlayerDoesNotExplode()
    {
        // Arrange
        GameObject target = new GameObject("TestEnemy");
        target.tag = "Enemy";
        Collider2D targetCollider = target.AddComponent<BoxCollider2D>();

        // Act
        InvokeTrigger(targetCollider);

        // Assert
        Assert.IsTrue(rocketObject.activeSelf);

        Object.DestroyImmediate(target);
    }

    [Test]
    public void OnTriggerEnter2D_PlayerWithoutHealth_DeactivatesRocketWithoutThrowing()
    {
        // Arrange
        GameObject player = new GameObject("TestPlayer");
        player.tag = "Player";
        Collider2D playerCollider = player.AddComponent<BoxCollider2D>();

        // Act and assert
        Assert.DoesNotThrow(() => InvokeTrigger(playerCollider));
        Assert.IsFalse(rocketObject.activeSelf);

        Object.DestroyImmediate(player);
    }

    private void InvokeTrigger(Collider2D other)
    {
        MethodInfo method = typeof(EnemyRocket).GetMethod(
            "OnTriggerEnter2D",
            BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.IsNotNull(method, "Missing method: OnTriggerEnter2D");
        method.Invoke(rocket, new object[] { other });
    }
}
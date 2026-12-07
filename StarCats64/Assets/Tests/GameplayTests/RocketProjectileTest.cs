using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public class RocketProjectileTest
{
    private GameObject rocketObject;
    private RocketProjectile rocket;

    [SetUp]
    public void SetUp()
    {
        rocketObject = new GameObject("TestRocketProjectile");
        rocket = rocketObject.AddComponent<RocketProjectile>();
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
    public void OnTriggerEnter2D_HittingEnemyDealsDamageAndDeactivatesRocket()
    {
        // Arrange
        GameObject enemy = new GameObject("TestEnemy");
        enemy.tag = "Enemy";

        HealthManager health = enemy.AddComponent<HealthManager>();
        health.SetMaxHealth(300);
        health.SetHealth(300);

        Collider2D enemyCollider = enemy.AddComponent<BoxCollider2D>();

        // Act
        InvokeTrigger(enemyCollider);

        // Assert
        Assert.AreEqual(200, health.GetHealth());
        Assert.IsFalse(rocketObject.activeSelf);

        Object.DestroyImmediate(enemy);
    }

    [Test]
    public void OnTriggerEnter2D_HittingNonEnemyDoesNotExplode()
    {
        // Arrange
        GameObject target = new GameObject("TestPlayer");
        target.tag = "Player";

        Collider2D targetCollider = target.AddComponent<BoxCollider2D>();

        // Act
        InvokeTrigger(targetCollider);

        // Assert
        Assert.IsTrue(rocketObject.activeSelf);

        Object.DestroyImmediate(target);
    }

    [Test]
    public void OnTriggerEnter2D_EnemyWithoutHealthStillExplodesRocket()
    {
        // Arrange
        GameObject enemy = new GameObject("TestEnemy");
        enemy.tag = "Enemy";

        Collider2D enemyCollider = enemy.AddComponent<BoxCollider2D>();

        // Act
        InvokeTrigger(enemyCollider);

        // Assert
        Assert.IsFalse(rocketObject.activeSelf);

        Object.DestroyImmediate(enemy);
    }

    [Test]
    public void Explode_WithoutPool_DeactivatesRocket()
    {
        // Act
        rocket.Explode();

        // Assert
        Assert.IsFalse(rocketObject.activeSelf);
    }

    private void InvokeTrigger(Collider2D other)
    {
        MethodInfo method = typeof(RocketProjectile).GetMethod(
            "OnTriggerEnter2D",
            BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.IsNotNull(method, "Missing method: OnTriggerEnter2D");
        method.Invoke(rocket, new object[] { other });
    }
}
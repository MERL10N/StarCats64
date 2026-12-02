using NUnit.Framework;
using UnityEngine;
using System.Reflection;

public class ProjectileTest
{
    private GameObject projectileObject;
    private GameObject targetObject;

    private HealthManager targetHealth;
    private BoxCollider2D targetCollider;

    [SetUp]
    public void SetUp()
    {
        projectileObject = new GameObject("TestProjectile");
        targetObject = new GameObject("TestTarget");

        targetHealth = targetObject.AddComponent<HealthManager>();
        targetCollider = targetObject.AddComponent<BoxCollider2D>();

        targetHealth.SetMaxHealth(50);
        targetHealth.SetHealth(50);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(projectileObject);
        Object.DestroyImmediate(targetObject);
    }

    // Player Projectile Tests

    [TestCase(50, 40)]
    [TestCase(11, 1)]
    [TestCase(10, 0)]
    [TestCase(9, 0)]
    [TestCase(0, 0)]
    public void PlayerProjectile_HitsEnemy_DealsDamage(
        int initialHealth, int expectedHealth)
    {
        // Arrange
        targetObject.tag = "Enemy";
        targetHealth.SetHealth(initialHealth);

        PlayerProjectile projectile = CreatePlayerProjectile();

        // Act
        TriggerCollision(projectile);

        // Assert
        Assert.AreEqual(expectedHealth, targetHealth.GetHealth());
        Assert.IsFalse(projectileObject.activeSelf);
    }

    [TestCase(0, 40)]
    [TestCase(2, 38)]
    [TestCase(5, 35)]
    [TestCase(40, 0)]
    public void PlayerProjectile_IncreasedDamage_DealsCorrectDamage(
        int bonusDamage, int expectedHealth)
    {
        // Arrange
        targetObject.tag = "Enemy";

        PlayerProjectile projectile = CreatePlayerProjectile();
        projectile.IncreaseDamage(bonusDamage);

        // Act
        TriggerCollision(projectile);

        // Assert
        Assert.AreEqual(expectedHealth, targetHealth.GetHealth());
    }

    [TestCase("Player")]
    [TestCase("Untagged")]
    public void PlayerProjectile_HitsInvalidTarget_DoesNothing(
        string targetTag)
    {
        // Arrange
        targetObject.tag = targetTag;
        PlayerProjectile projectile = CreatePlayerProjectile();

        // Act
        TriggerCollision(projectile);

        // Assert
        Assert.AreEqual(50, targetHealth.GetHealth());
        Assert.IsTrue(projectileObject.activeSelf);
    }

    [Test]
    public void PlayerProjectile_EnemyWithoutHealth_DoesNotThrow()
    {
        // Arrange
        targetObject.tag = "Enemy";
        Object.DestroyImmediate(targetHealth);

        PlayerProjectile projectile = CreatePlayerProjectile();

        // Act and Assert
        Assert.DoesNotThrow(() => TriggerCollision(projectile));
        Assert.IsFalse(projectileObject.activeSelf);
    }

    // Enemy Projectile Tests

    [TestCase(50, 40)]
    [TestCase(11, 1)]
    [TestCase(10, 0)]
    [TestCase(9, 0)]
    [TestCase(0, 0)]
    public void EnemyProjectile_HitsPlayer_DealsDamage(
        int initialHealth, int expectedHealth)
    {
        // Arrange
        targetObject.tag = "Player";
        targetHealth.SetHealth(initialHealth);

        EnemyProjectile projectile =
            projectileObject.AddComponent<EnemyProjectile>();

        // Act
        TriggerCollision(projectile);

        // Assert
        Assert.AreEqual(expectedHealth, targetHealth.GetHealth());
        Assert.IsFalse(projectileObject.activeSelf);
    }

    [TestCase("Enemy")]
    [TestCase("Untagged")]
    public void EnemyProjectile_HitsInvalidTarget_DoesNothing(
        string targetTag)
    {
        // Arrange
        targetObject.tag = targetTag;

        EnemyProjectile projectile =
            projectileObject.AddComponent<EnemyProjectile>();

        // Act
        TriggerCollision(projectile);

        // Assert
        Assert.AreEqual(50, targetHealth.GetHealth());
        Assert.IsTrue(projectileObject.activeSelf);
    }

    [Test]
    public void EnemyProjectile_PlayerWithoutHealth_DoesNotThrow()
    {
        // Arrange
        targetObject.tag = "Player";
        Object.DestroyImmediate(targetHealth);

        EnemyProjectile projectile =
            projectileObject.AddComponent<EnemyProjectile>();

        // Act and Assert
        Assert.DoesNotThrow(() => TriggerCollision(projectile));
        Assert.IsFalse(projectileObject.activeSelf);
    }

    // Helper Methods

    private PlayerProjectile CreatePlayerProjectile()
    {
        PlayerProjectile projectile =
            projectileObject.AddComponent<PlayerProjectile>();

        MethodInfo start = typeof(PlayerProjectile).GetMethod(
            "Start",
            BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.IsNotNull(start);
        start.Invoke(projectile, null);

        return projectile;
    }

    private void TriggerCollision(MonoBehaviour projectile)
    {
        MethodInfo collision = projectile.GetType().GetMethod(
            "OnTriggerEnter2D",
            BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.IsNotNull(collision);

        collision.Invoke(
            projectile,
            new object[] { targetCollider });
    }
}
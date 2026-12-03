using NUnit.Framework;
using UnityEngine;
using UnityEngine.Pool;
using System.Reflection;

public class ObjectPoolTest
{
    private ObjectPool<GameObject> playerPool;
    private ObjectPool<EnemyProjectile> enemyPool;

    private GameObject target;
    private HealthManager health;
    private BoxCollider2D targetCollider;

    private GameObject playerProjectileObj;
    private EnemyProjectile enemyProjectile;

    [SetUp]
    public void SetUp()
    {
        playerPool = new ObjectPool<GameObject>(
            createFunc: () =>
                new GameObject("TestPlayerProjectile"),

            actionOnGet: obj => obj.SetActive(true),
            actionOnRelease: obj => obj.SetActive(false),
            actionOnDestroy: obj => Object.DestroyImmediate(obj),

            collectionCheck: true,
            defaultCapacity: 2,
            maxSize: 5
        );

        enemyPool = new ObjectPool<EnemyProjectile>(
            createFunc: () =>
            {
                GameObject obj =
                    new GameObject("TestEnemyProjectile");

                obj.SetActive(false);

                return obj.AddComponent<EnemyProjectile>();
            },

            actionOnGet: proj => { },

            actionOnRelease: proj =>
                proj.gameObject.SetActive(false),

            actionOnDestroy: proj =>
                Object.DestroyImmediate(proj.gameObject),

            collectionCheck: true,
            defaultCapacity: 2,
            maxSize: 5
        );

        target = new GameObject("TestTarget");

        health = target.AddComponent<HealthManager>();

        targetCollider =
            target.AddComponent<BoxCollider2D>();

        health.SetMaxHealth(50);
        health.SetHealth(50);

        playerProjectileObj = playerPool.Get();
        enemyProjectile = enemyPool.Get();

        enemyProjectile.bulletPool = enemyPool;
    }

    [TearDown]
    public void TearDown()
    {
        if (playerPool.CountActive > 0)
        {
            playerPool.Release(playerProjectileObj);
        }

        if (enemyPool.CountActive > 0)
        {
            enemyPool.Release(enemyProjectile);
        }

        playerPool.Clear();
        enemyPool.Clear();

        Object.DestroyImmediate(target);
    }

    // Player Projectile Pool Tests

    [Test]
    public void PlayerProjectile_HitsEnemy_ReturnsToPool()
    {
        // Arrange
        target.tag = "Enemy";

        PlayerProjectile bullet =
            CreatePlayerProjectile();

        // Act
        TriggerCollision(bullet);

        // Assert
        Assert.AreEqual(1, playerPool.CountInactive);
        Assert.AreEqual(0, playerPool.CountActive);
        Assert.IsFalse(playerProjectileObj.activeSelf);
        Assert.AreEqual(40, health.GetHealth());
    }

    [TestCase("Player")]
    [TestCase("Untagged")]
    public void PlayerProjectile_InvalidTarget_RemainsActive(
        string targetTag)
    {
        // Arrange
        target.tag = targetTag;

        PlayerProjectile bullet =
            CreatePlayerProjectile();

        // Act
        TriggerCollision(bullet);

        // Assert
        Assert.AreEqual(0, playerPool.CountInactive);
        Assert.AreEqual(1, playerPool.CountActive);
        Assert.IsTrue(playerProjectileObj.activeSelf);
        Assert.AreEqual(50, health.GetHealth());
    }

    [Test]
    public void PlayerProjectile_ReleasedObject_CanBeReused()
    {
        // Arrange
        target.tag = "Enemy";

        PlayerProjectile bullet =
            CreatePlayerProjectile();

        // Act
        TriggerCollision(bullet);

        GameObject reusedProjectile = playerPool.Get();

        // Assert
        Assert.AreSame(
            playerProjectileObj, reusedProjectile);

        Assert.IsTrue(reusedProjectile.activeSelf);
        Assert.AreEqual(1, playerPool.CountAll);
        Assert.AreEqual(1, playerPool.CountActive);
    }

    // Enemy Projectile Pool Tests

    [Test]
    public void EnemyProjectile_HitsPlayer_ReturnsToPool()
    {
        // Arrange
        target.tag = "Player";

        // Act
        TriggerCollision(enemyProjectile);

        // Assert
        Assert.AreEqual(1, enemyPool.CountInactive);
        Assert.AreEqual(0, enemyPool.CountActive);
        Assert.IsFalse(enemyProjectile.gameObject.activeSelf);
        Assert.AreEqual(40, health.GetHealth());
    }

    [TestCase("Enemy")]
    [TestCase("Untagged")]
    public void EnemyProjectile_InvalidTarget_RemainsCheckedOut(
        string targetTag)
    {
        // Arrange
        target.tag = targetTag;

        // Act
        TriggerCollision(enemyProjectile);

        // Assert
        Assert.AreEqual(0, enemyPool.CountInactive);
        Assert.AreEqual(1, enemyPool.CountActive);
        Assert.AreEqual(50, health.GetHealth());
    }

    [Test]
    public void EnemyProjectile_ReleasedObject_CanBeReused()
    {
        // Arrange
        target.tag = "Player";

        // Act
        TriggerCollision(enemyProjectile);

        EnemyProjectile reusedProjectile =
            enemyPool.Get();

        // Assert
        Assert.AreSame(enemyProjectile, reusedProjectile);
        Assert.AreEqual(1, enemyPool.CountAll);
        Assert.AreEqual(1, enemyPool.CountActive);
        Assert.AreEqual(0, enemyPool.CountInactive);
    }

    // Duplicate Release Protection

    [Test]
    public void EnemyProjectile_ReturnToPool_PreventsDoubleRelease()
    {
        // Arrange
        target.tag = "Player";

        TriggerCollision(enemyProjectile);

        // Act
        Assert.DoesNotThrow(
            () => InvokeMethod(
                enemyProjectile, "ReturnToPool"));

        // Assert
        Assert.AreEqual(1, enemyPool.CountInactive);
        Assert.AreEqual(0, enemyPool.CountActive);
        Assert.AreEqual(1, enemyPool.CountAll);
    }

    // Helper Methods

    private PlayerProjectile CreatePlayerProjectile()
    {
        PlayerProjectile bullet =
            playerProjectileObj.AddComponent<PlayerProjectile>();

        bullet.BulletPool = playerPool;

        InvokeMethod(bullet, "Start");

        return bullet;
    }

    private void TriggerCollision(MonoBehaviour bullet)
    {
        InvokeMethod(
            bullet,
            "OnTriggerEnter2D",
            targetCollider);
    }

    private void InvokeMethod(
        object targetObject,
        string methodName,
        params object[] arguments)
    {
        MethodInfo method =
            targetObject.GetType().GetMethod(
                methodName,
                BindingFlags.Instance |
                BindingFlags.NonPublic);

        Assert.IsNotNull(
            method, "Missing method: " + methodName);

        method.Invoke(targetObject, arguments);
    }
}
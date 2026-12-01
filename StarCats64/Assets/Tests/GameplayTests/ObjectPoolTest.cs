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
            createFunc: () => new GameObject("TestPlayerProjectile"),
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
                GameObject obj = new GameObject("TestEnemyProjectile");
                return obj.AddComponent<EnemyProjectile>();
            },
            actionOnGet: proj => proj.gameObject.SetActive(true),
            actionOnRelease: proj => proj.gameObject.SetActive(false),
            actionOnDestroy: proj => Object.DestroyImmediate(proj.gameObject),
            collectionCheck: true,
            defaultCapacity: 2,
            maxSize: 5
        );

        target = new GameObject("TestTarget");
        health = target.AddComponent<HealthManager>();
        targetCollider = target.AddComponent<BoxCollider2D>();

        health.SetMaxHealth(50);
        health.SetHealth(50);

        playerProjectileObj = playerPool.Get();
        enemyProjectile = enemyPool.Get();
    }

    [TearDown]
    public void TearDown()
    {
        if (playerProjectileObj != null && playerProjectileObj.activeSelf)
        {
            playerPool.Release(playerProjectileObj);
        }

        if (enemyProjectile != null && enemyProjectile.gameObject.activeSelf)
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
            playerProjectileObj.AddComponent<PlayerProjectile>();

        bullet.BulletPool = playerPool;
        bullet.IncreaseDamage(10);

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
    public void PlayerProjectile_InvalidTarget_RemainsActive(string targetTag)
    {
        // Arrange
        target.tag = targetTag;

        PlayerProjectile bullet =
            playerProjectileObj.AddComponent<PlayerProjectile>();

        bullet.BulletPool = playerPool;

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
            playerProjectileObj.AddComponent<PlayerProjectile>();

        bullet.BulletPool = playerPool;

        // Act
        TriggerCollision(bullet);
        GameObject reusedProjectile = playerPool.Get();

        // Assert
        Assert.AreSame(playerProjectileObj, reusedProjectile);
        Assert.IsTrue(reusedProjectile.activeSelf);
        Assert.AreEqual(1, playerPool.CountAll);
    }

    // Enemy Projectile Pool Tests

    [Test]
    public void EnemyProjectile_HitsPlayer_ReturnsToPool()
    {
        // Arrange
        target.tag = "Player";
        enemyProjectile.bulletPool = enemyPool;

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
    public void EnemyProjectile_InvalidTarget_RemainsActive(string targetTag)
    {
        // Arrange
        target.tag = targetTag;
        enemyProjectile.bulletPool = enemyPool;

        // Act
        TriggerCollision(enemyProjectile);

        // Assert
        Assert.AreEqual(0, enemyPool.CountInactive);
        Assert.AreEqual(1, enemyPool.CountActive);
        Assert.IsTrue(enemyProjectile.gameObject.activeSelf);
        Assert.AreEqual(50, health.GetHealth());
    }

    [Test]
    public void EnemyProjectile_ReleasedObject_CanBeReused()
    {
        // Arrange
        target.tag = "Player";
        enemyProjectile.bulletPool = enemyPool;

        // Act
        TriggerCollision(enemyProjectile);
        EnemyProjectile reusedProjectile = enemyPool.Get();

        // Assert
        Assert.AreSame(enemyProjectile, reusedProjectile);
        Assert.IsTrue(reusedProjectile.gameObject.activeSelf);
        Assert.AreEqual(1, enemyPool.CountAll);
    }

    // Collision Helper

    private void TriggerCollision(MonoBehaviour bullet)
    {
        MethodInfo method = bullet.GetType().GetMethod(
            "OnTriggerEnter2D",
            BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.IsNotNull(method);

        method.Invoke(
            bullet,
            new object[] { targetCollider });
    }
}

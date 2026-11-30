using NUnit.Framework;
using UnityEngine;
using UnityEngine.Pool;
using System.Reflection;

public class ObjectPoolTest
{
    private ObjectPool<GameObject> pool;
    private GameObject target;
    private HealthManager health;
    private BoxCollider2D targetCollider;
    private GameObject projectile;

    [SetUp]
    public void SetUp()
    {
        pool = new ObjectPool<GameObject>(
            createFunc: () => new GameObject("TestProjectile"),
            actionOnGet: obj => obj.SetActive(true),
            actionOnRelease: obj => obj.SetActive(false),
            actionOnDestroy: obj => Object.DestroyImmediate(obj),
            collectionCheck: true,
            defaultCapacity: 2,
            maxSize: 5
        );

        target = new GameObject("TestTarget");
        health = target.AddComponent<HealthManager>();
        targetCollider = target.AddComponent<BoxCollider2D>();

        health.SetMaxHealth(50);
        health.SetHealth(50);

        projectile = pool.Get();
    }

    [TearDown]
    public void TearDown()
    {
        if (projectile != null && projectile.activeSelf)
        {
            pool.Release(projectile);
        }

        pool.Clear();
        Object.DestroyImmediate(target);
    }

    // Player Projectile Pool Tests

    [Test]
    public void PlayerProjectile_HitsEnemy_ReturnsToPool()
    {
        // Arrange
        target.tag = "Enemy";

        PlayerProjectile bullet =
            projectile.AddComponent<PlayerProjectile>();

        bullet.BulletPool = pool;
        bullet.IncreaseDamage(10);

        // Act
        TriggerCollision(bullet);

        // Assert
        Assert.AreEqual(1, pool.CountInactive);
        Assert.AreEqual(0, pool.CountActive);
        Assert.IsFalse(projectile.activeSelf);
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
            projectile.AddComponent<PlayerProjectile>();

        bullet.BulletPool = pool;

        // Act
        TriggerCollision(bullet);

        // Assert
        Assert.AreEqual(0, pool.CountInactive);
        Assert.AreEqual(1, pool.CountActive);
        Assert.IsTrue(projectile.activeSelf);
        Assert.AreEqual(50, health.GetHealth());
    }

    [Test]
    public void PlayerProjectile_ReleasedObject_CanBeReused()
    {
        // Arrange
        target.tag = "Enemy";

        PlayerProjectile bullet =
            projectile.AddComponent<PlayerProjectile>();

        bullet.BulletPool = pool;

        // Act
        TriggerCollision(bullet);
        GameObject reusedProjectile = pool.Get();

        // Assert
        Assert.AreSame(projectile, reusedProjectile);
        Assert.IsTrue(reusedProjectile.activeSelf);
        Assert.AreEqual(1, pool.CountAll);
    }

    // Enemy Projectile Pool Tests

    [Test]
    public void EnemyProjectile_HitsPlayer_ReturnsToPool()
    {
        // Arrange
        target.tag = "Player";

        EnemyProjectile bullet =
            projectile.AddComponent<EnemyProjectile>();

        bullet.bulletPool = pool;

        // Act
        TriggerCollision(bullet);

        // Assert
        Assert.AreEqual(1, pool.CountInactive);
        Assert.AreEqual(0, pool.CountActive);
        Assert.IsFalse(projectile.activeSelf);
        Assert.AreEqual(40, health.GetHealth());
    }

    [TestCase("Enemy")]
    [TestCase("Untagged")]
    public void EnemyProjectile_InvalidTarget_RemainsActive(
        string targetTag)
    {
        // Arrange
        target.tag = targetTag;

        EnemyProjectile bullet =
            projectile.AddComponent<EnemyProjectile>();

        bullet.bulletPool = pool;

        // Act
        TriggerCollision(bullet);

        // Assert
        Assert.AreEqual(0, pool.CountInactive);
        Assert.AreEqual(1, pool.CountActive);
        Assert.IsTrue(projectile.activeSelf);
        Assert.AreEqual(50, health.GetHealth());
    }

    [Test]
    public void EnemyProjectile_ReleasedObject_CanBeReused()
    {
        // Arrange
        target.tag = "Player";

        EnemyProjectile bullet =
            projectile.AddComponent<EnemyProjectile>();

        bullet.bulletPool = pool;

        // Act
        TriggerCollision(bullet);
        GameObject reusedProjectile = pool.Get();

        // Assert
        Assert.AreSame(projectile, reusedProjectile);
        Assert.IsTrue(reusedProjectile.activeSelf);
        Assert.AreEqual(1, pool.CountAll);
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
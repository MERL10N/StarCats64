using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Pool;

public class EnemyObjectPoolTest
{
    private GameObject enemyObject;
    private GameObject dependenciesObject;
    private GameObject bossObject;
    private GameObject rocketPrefab;
    private GameObject explosionPrefab;

    private Enemy enemy;
    private EnemyBoss boss;
    private ReferenceManager referenceManager;
    private ObjectPool<GameObject> enemyPool;
    private ObjectPool<GameObject> bossRocketPool;
    private GameObject bossRocket;

    [SetUp]
    public void SetUp()
    {
        dependenciesObject = new GameObject("TestDependencies");
        dependenciesObject.SetActive(false);

        AudioManager audioManager =
            dependenciesObject.AddComponent<AudioManager>();

        audioManager.explodeSource =
            dependenciesObject.AddComponent<AudioSource>();

        referenceManager =
            dependenciesObject.AddComponent<ReferenceManager>();

        referenceManager.AudioManager = audioManager;

        enemyObject = new GameObject("TestEnemy");
        enemyObject.SetActive(false);

        enemy = enemyObject.AddComponent<Enemy>();

        SetEnemyField(
            "referenceManager",
            referenceManager);

        enemyPool = new ObjectPool<GameObject>(
            createFunc: () => enemyObject,
            actionOnGet: _ => { },
            actionOnRelease: obj => obj.SetActive(false),
            actionOnDestroy: obj => Object.DestroyImmediate(obj),
            collectionCheck: true,
            defaultCapacity: 1,
            maxSize: 1);

        enemy.SetPool(enemyPool);
        enemyPool.Get();

        bossObject = new GameObject("TestBoss");
        bossObject.SetActive(false);
        boss = bossObject.AddComponent<EnemyBoss>();

        rocketPrefab = new GameObject("TestBossRocketPrefab");
        rocketPrefab.SetActive(false);
        rocketPrefab.AddComponent<EnemyRocket>();

        explosionPrefab = new GameObject("TestExplosionPrefab");
        explosionPrefab.SetActive(false);
    }

    [TearDown]
    public void TearDown()
    {
        if (enemyPool != null)
        {
            if (enemyPool.CountActive > 0)
            {
                enemyPool.Release(enemyObject);
            }

            enemyPool.Clear();
        }

        if (bossRocketPool != null)
        {
            if (bossRocketPool.CountActive > 0)
            {
                bossRocketPool.Release(bossRocket);
            }

            bossRocketPool.Clear();
        }

        DestroyIfNotDestroyed(dependenciesObject);
        DestroyIfNotDestroyed(enemyObject);
        DestroyIfNotDestroyed(bossObject);
        DestroyIfNotDestroyed(rocketPrefab);
        DestroyIfNotDestroyed(explosionPrefab);
    }

    [Test]
    public void EnemyDies_ReturnsEnemyToAssignedPool()
    {
        // Act
        enemy.Dies();

        // Assert
        Assert.IsFalse(enemyObject.activeSelf);
        Assert.AreEqual(0, enemyPool.CountActive);
        Assert.AreEqual(1, enemyPool.CountInactive);
    }

    [Test]
    public void EnemyDies_WhenCalledTwice_DoesNotReleaseTwice()
    {
        // Act
        enemy.Dies();
        enemy.Dies();

        // Assert
        Assert.AreEqual(0, enemyPool.CountActive);
        Assert.AreEqual(1, enemyPool.CountInactive);
        Assert.AreEqual(1, enemyPool.CountAll);
    }

    [Test]
    public void BossRocketPool_AssignsPoolAndExplosionPrefab()
    {
        // Arrange
        SetBossField(
            "explosionPrefab",
            explosionPrefab);

        bossRocketPool = CreateBossRocketPool();
        bossRocket = bossRocketPool.Get();

        // Assert
        EnemyRocket rocket =
            bossRocket.GetComponent<EnemyRocket>();

        Assert.IsNotNull(rocket);
        Assert.AreSame(bossRocketPool, rocket.rocketPool);
        Assert.AreSame(explosionPrefab, rocket.explosionPrefab);
    }

    [Test]
    public void BossRocketPool_ReleasedRocketCanBeReused()
    {
        // Arrange
        bossRocketPool = CreateBossRocketPool();
        bossRocket = bossRocketPool.Get();

        // Act
        bossRocketPool.Release(bossRocket);

        GameObject reusedRocket =
            bossRocketPool.Get();

        // Assert
        Assert.AreSame(bossRocket, reusedRocket);
        Assert.IsTrue(reusedRocket.activeSelf);
        Assert.AreEqual(1, bossRocketPool.CountAll);
        Assert.AreEqual(1, bossRocketPool.CountActive);
        Assert.AreEqual(0, bossRocketPool.CountInactive);
    }

    private ObjectPool<GameObject> CreateBossRocketPool()
    {
        MethodInfo method = typeof(EnemyBoss).GetMethod(
            "CreateProjectilePool",
            BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.IsNotNull(method, "Missing method: CreateProjectilePool");

        return (ObjectPool<GameObject>)method.Invoke(
            boss,
            new object[] { rocketPrefab, 1, 2 });
    }

    private void SetEnemyField(string name, object value)
    {
        FieldInfo field = typeof(Enemy).GetField(
            name,
            BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.IsNotNull(field, "Missing field: " + name);
        field.SetValue(enemy, value);
    }

    private void SetBossField(string name, object value)
    {
        FieldInfo field = typeof(EnemyBoss).GetField(
            name,
            BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.IsNotNull(field, "Missing field: " + name);
        field.SetValue(boss, value);
    }

    private void DestroyIfNotDestroyed(GameObject gameObject)
    {
        if (gameObject != null)
        {
            Object.DestroyImmediate(gameObject);
        }
    }
}
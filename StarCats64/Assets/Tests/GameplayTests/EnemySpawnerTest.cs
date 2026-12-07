using NUnit.Framework;
using UnityEngine;
using UnityEngine.Pool;
using System.Reflection;
using System.Collections;
using System.Collections.Generic;

public class EnemySpawnerTest
{
    private GameObject spawnerObject;
    private GameObject cameraObject;

    private EnemySpawner spawner;
    private Camera testCamera;
    private ObjectPool<GameObject> pool;

    private List<GameObject> enemies;

    private UnityEngine.Random.State originalRandomState;

    [SetUp]
    public void SetUp()
    {
        originalRandomState = Random.state;
        Random.InitState(12345);

        enemies = new List<GameObject>();

        spawnerObject = new GameObject("TestSpawner");

        spawnerObject.transform.position =
            new Vector3(0f, 8f, 0f);

        spawner =
            spawnerObject.AddComponent<EnemySpawner>();

        cameraObject = new GameObject("TestCamera");
        testCamera = cameraObject.AddComponent<Camera>();

        testCamera.orthographic = true;
        testCamera.orthographicSize = 5f;

        cameraObject.transform.position =
            new Vector3(0f, 0f, -10f);

        pool = new ObjectPool<GameObject>(
            createFunc: () =>
            {
                GameObject enemy =
                    new GameObject("TestEnemy");

                enemy.SetActive(false);
                enemies.Add(enemy);

                return enemy;
            },

            actionOnGet: obj => { },

            actionOnRelease: obj => obj.SetActive(false),

            actionOnDestroy:
                obj => Object.DestroyImmediate(obj),

            collectionCheck: true,
            defaultCapacity: 10,
            maxSize: 50
        );

        var pools = new Dictionary<
            EnemySpawner.EnemyType,
            ObjectPool<GameObject>>();

        pools.Add(
            EnemySpawner.EnemyType.ShibaBrown, pool);

        var availableTypes =
            new List<EnemySpawner.EnemyType>
            {
                EnemySpawner.EnemyType.ShibaBrown
            };

        SetField("enemyPools", pools);
        SetField("availableTypes", availableTypes);
        SetField("mainCamera", testCamera);

        SetField("minimumSpawnTime", 2f);
        SetField("maximumSpawnTime", 2f);

        SetField("currentWave", 1);
        SetField("isWaveActive", false);
    }

    [TearDown]
    public void TearDown()
    {
        pool.Clear();

        foreach (GameObject enemy in enemies)
        {
            if (enemy != null)
            {
                Object.DestroyImmediate(enemy);
            }
        }

        Object.DestroyImmediate(spawnerObject);
        Object.DestroyImmediate(cameraObject);

        Random.state = originalRandomState;
    }

    // Wave State Tests

    [Test]
    public void GetCurrentWave_InitiallyReturnsOne()
    {
        Assert.AreEqual(1, spawner.GetCurrentWave());
    }

    [TestCase(1)]
    [TestCase(2)]
    [TestCase(5)]
    [TestCase(10)]
    public void GetCurrentWave_ReturnsCurrentWave(int wave)
    {
        // Arrange
        SetField("currentWave", wave);

        // Assert
        Assert.AreEqual(wave, spawner.GetCurrentWave());
    }

    [TestCase(true)]
    [TestCase(false)]
    public void GetWaveActive_ReturnsCurrentStatus(
        bool active)
    {
        // Arrange
        SetField("isWaveActive", active);

        // Assert
        Assert.AreEqual(active, spawner.GetWaveActive());
    }

    // Wave Spawning Tests

    [Test]
    public void SpawnWave_ActivatesWave()
    {
        // Arrange
        SetField("waveEnemyTotalCount", 1);

        IEnumerator routine =
            (IEnumerator)InvokeMethod("SpawnWave");

        // Act
        routine.MoveNext();

        // Assert
        Assert.IsTrue(spawner.GetWaveActive());
    }

    [Test]
    public void SpawnWave_WaitsBeforeSpawning()
    {
        // Arrange
        SetField("waveEnemyTotalCount", 1);

        IEnumerator routine =
            (IEnumerator)InvokeMethod("SpawnWave");

        // Act
        bool waiting = routine.MoveNext();

        // Assert
        Assert.IsTrue(waiting);
        Assert.IsInstanceOf<WaitForSeconds>(
            routine.Current);

        Assert.AreEqual(0, pool.CountActive);
    }

    [TestCase(1)]
    [TestCase(5)]
    [TestCase(11)]
    public void SpawnWave_SpawnsRequiredEnemyCount(
        int count)
    {
        // Arrange
        SetField("waveEnemyTotalCount", count);

        IEnumerator routine =
            (IEnumerator)InvokeMethod("SpawnWave");

        // Act
        for (int i = 0; i < count; i++)
        {
            Assert.IsTrue(routine.MoveNext());
        }

        Assert.IsFalse(routine.MoveNext());

        // Assert
        Assert.AreEqual(count, pool.CountActive);
        Assert.AreEqual(count, enemies.Count);
        Assert.IsFalse(spawner.GetWaveActive());
    }

    [Test]
    public void SpawnWave_ZeroEnemies_CompletesImmediately()
    {
        // Arrange
        SetField("waveEnemyTotalCount", 0);

        IEnumerator routine =
            (IEnumerator)InvokeMethod("SpawnWave");

        // Act
        bool result = routine.MoveNext();

        // Assert
        Assert.IsFalse(result);
        Assert.AreEqual(0, pool.CountActive);
        Assert.IsFalse(spawner.GetWaveActive());
    }

    // Missing Enemy Type Tests

    [Test]
    public void SpawnEnemy_NoAvailableTypes_DoesNotSpawn()
    {
        // Arrange
        SetField(
            "availableTypes",
            new List<EnemySpawner.EnemyType>());

        // Act
        InvokeMethod("SpawnEnemy");

        // Assert
        Assert.AreEqual(0, pool.CountActive);
    }

    [Test]
    public void SpawnEnemy_NullAvailableTypes_DoesNotSpawn()
    {
        // Arrange
        SetField("availableTypes", null);

        // Act
        InvokeMethod("SpawnEnemy");

        // Assert
        Assert.AreEqual(0, pool.CountActive);
    }

    // Spawn Position Tests

    [TestCase(0f)]
    [TestCase(5f)]
    [TestCase(8f)]
    public void SpawnEnemy_UsesSpawnerVerticalPosition(
        float height)
    {
        // Arrange
        spawnerObject.transform.position =
            new Vector3(0f, height, 0f);

        // Act
        InvokeMethod("SpawnEnemy");

        // Assert
        Assert.AreEqual(
            height,
            enemies[0].transform.position.y,
            0.0001f);
    }

    [Test]
    public void SpawnEnemy_StaysWithinCameraBounds()
    {
        // Arrange
        float minimumX =
            testCamera.ScreenToWorldPoint(
                new Vector3(0f, 1f, 0f)).x;

        float maximumX =
            testCamera.ScreenToWorldPoint(
                new Vector3(Screen.width, 1f, 0f)).x;

        // Act and Assert
        for (int i = 0; i < 20; i++)
        {
            InvokeMethod("SpawnEnemy");

            Assert.That(
                enemies[i].transform.position.x,
                Is.InRange(minimumX, maximumX));
        }
    }

    [Test]
    public void SpawnEnemy_UsesDefaultRotation()
    {
        // Act
        InvokeMethod("SpawnEnemy");

        // Assert
        Assert.Less(
            Quaternion.Angle(
                Quaternion.identity,
                enemies[0].transform.rotation),
            0.01f);
    }

    [Test]
    public void SpawnEnemy_ActivatesEnemy()
    {
        // Act
        InvokeMethod("SpawnEnemy");

        // Assert
        Assert.IsTrue(enemies[0].activeSelf);
    }

    // Object Pool Tests

    [TestCase(1)]
    [TestCase(5)]
    [TestCase(10)]
    public void SpawnEnemy_MultipleSpawns_UpdatesPool(
        int count)
    {
        // Act
        for (int i = 0; i < count; i++)
        {
            InvokeMethod("SpawnEnemy");
        }

        // Assert
        Assert.AreEqual(count, pool.CountActive);
        Assert.AreEqual(count, enemies.Count);
    }

    [Test]
    public void SpawnEnemy_ReusesReleasedEnemy()
    {
        // Arrange
        InvokeMethod("SpawnEnemy");

        GameObject originalEnemy = enemies[0];

        pool.Release(originalEnemy);

        // Act
        InvokeMethod("SpawnEnemy");

        // Assert
        Assert.AreEqual(1, enemies.Count);
        Assert.AreEqual(1, pool.CountActive);
        Assert.IsTrue(originalEnemy.activeSelf);
    }

    // Enemy Type Tests

    [TestCase(EnemySpawner.EnemyType.ShibaBrown)]
    [TestCase(EnemySpawner.EnemyType.ShibaYellow)]
    [TestCase(EnemySpawner.EnemyType.ShibaWhite)]
    public void SpawnEnemy_UsesConfiguredEnemyType(
        EnemySpawner.EnemyType enemyType)
    {
        // Arrange
        var pools = new Dictionary<
            EnemySpawner.EnemyType,
            ObjectPool<GameObject>>();

        pools.Add(enemyType, pool);

        SetField("enemyPools", pools);

        SetField(
            "availableTypes",
            new List<EnemySpawner.EnemyType>
            {
                enemyType
            });

        // Act
        InvokeMethod("SpawnEnemy");

        // Assert
        Assert.AreEqual(1, pool.CountActive);
        Assert.IsTrue(enemies[0].activeSelf);
    }

    // Reflection Helpers

    private void SetField(string name, object value)
    {
        FieldInfo field = typeof(EnemySpawner).GetField(
            name,
            BindingFlags.Instance |
            BindingFlags.NonPublic);

        Assert.IsNotNull(field, "Missing field: " + name);

        field.SetValue(spawner, value);
    }

    private object InvokeMethod(string name)
    {
        MethodInfo method =
            typeof(EnemySpawner).GetMethod(
                name,
                BindingFlags.Instance |
                BindingFlags.NonPublic);

        Assert.IsNotNull(method, "Missing method: " + name);

        return method.Invoke(spawner, null);
    }

    private GameObject configuredEnemyPrefab;
    private GameObject configuredEnemy;
    private GameObject bossPrefab;
    private GameObject spawnedBoss;
    private ObjectPool<GameObject> configuredPool;
    private bool poolDisposed;

    [Test]
    public void InitializeEnemyPools_AssignsPoolAndSpawnerToEnemy()
    {
        // Arrange
        configuredEnemyPrefab =
            new GameObject("TestConfiguredEnemyPrefab");

        configuredEnemyPrefab.SetActive(false);
        configuredEnemyPrefab.AddComponent<Enemy>();

        EnemySpawner.EnemyConfig config =
            new EnemySpawner.EnemyConfig
            {
                enemyType = EnemySpawner.EnemyType.ShibaBrown,
                enemyPrefab = configuredEnemyPrefab,
                initialPoolSize = 1
            };

        SetField("enemyConfigs", new[] { config });

        // Act
        InvokeMethod("InitializeEnemyPools");

        Dictionary<EnemySpawner.EnemyType, ObjectPool<GameObject>> pools =
            GetField<Dictionary<EnemySpawner.EnemyType, ObjectPool<GameObject>>>(
                "enemyPools");

        configuredPool =
            pools[EnemySpawner.EnemyType.ShibaBrown];

        configuredEnemy = configuredPool.Get();

        Enemy pooledEnemy =
            configuredEnemy.GetComponentInChildren<Enemy>(true);

        // Assert
        Assert.IsNotNull(pooledEnemy);
        Assert.AreSame(configuredPool, GetEnemyPool(pooledEnemy));
        Assert.AreSame(spawner, GetEnemySpawner(pooledEnemy));
        Assert.IsFalse(configuredEnemy.activeSelf);
    }

    [Test]
    public void ClearAllEnemies_DisposesPoolsAndResetsWave()
    {
        // Arrange
        GameObject pooledEnemy = pool.Get();
        pool.Release(pooledEnemy);

        var pools =
            new Dictionary<
                EnemySpawner.EnemyType,
                ObjectPool<GameObject>>();

        pools.Add(
            EnemySpawner.EnemyType.ShibaBrown,
            pool);

        SetField("enemyPools", pools);
        SetField("currentWave", 4);

        // Act
        spawner.ClearAllEnemies();
        poolDisposed = true;

        // Assert
        Assert.AreEqual(1, spawner.GetCurrentWave());
        Assert.IsTrue(pooledEnemy == null);
    }

    [Test]
    public void SpawnBoss_SpawnsAtSpawnerHeightWithIdentityRotation()
    {
        // Arrange
        bossPrefab = new GameObject("TestBossPrefab");
        bossPrefab.SetActive(false);

        spawnerObject.transform.position =
            new Vector3(0f, 8f, 0f);

        SetField("enemyBossPrefab", bossPrefab);

        // Act
        spawner.SpawnBoss();

        spawnedBoss =
            GameObject.Find("TestBossPrefab(Clone)");

        // Assert
        Assert.IsNotNull(spawnedBoss);
        Assert.AreEqual(
            new Vector3(0f, 8f, 0f),
            spawnedBoss.transform.position);

        Assert.Less(
            Quaternion.Angle(
                Quaternion.identity,
                spawnedBoss.transform.rotation),
            0.01f);
    }

    private ObjectPool<GameObject> GetEnemyPool(Enemy enemy)
    {
        FieldInfo field = typeof(Enemy).GetField(
            "enemyPool",
            BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.IsNotNull(field, "Missing field: enemyPool");
        return (ObjectPool<GameObject>)field.GetValue(enemy);
    }

    private EnemySpawner GetEnemySpawner(Enemy enemy)
    {
        FieldInfo field = typeof(Enemy).GetField(
            "spawner",
            BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.IsNotNull(field, "Missing field: spawner");
        return (EnemySpawner)field.GetValue(enemy);
    }

    private T GetField<T>(string name)
    {
        FieldInfo field = typeof(EnemySpawner).GetField(
            name,
            BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.IsNotNull(field, "Missing field: " + name);
        return (T)field.GetValue(spawner);
    }
}
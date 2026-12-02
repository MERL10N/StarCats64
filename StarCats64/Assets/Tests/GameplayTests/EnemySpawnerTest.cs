using NUnit.Framework;
using UnityEngine;
using UnityEngine.Pool;
using System.Reflection;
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

                enemies.Add(enemy);
                return enemy;
            },

            actionOnGet: obj => obj.SetActive(true),
            actionOnRelease: obj => obj.SetActive(false),

            actionOnDestroy:
                obj => Object.DestroyImmediate(obj),

            collectionCheck: true,
            defaultCapacity: 10,
            maxSize: 50
        );

        SetField("enemyPool", pool);
        SetField("mainCamera", testCamera);
        SetField("minimumSpawnTime", 2f);
        SetField("maximumSpawnTime", 2f);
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

    // Spawn Interval Tests

    [TestCase(0f)]
    [TestCase(1f)]
    [TestCase(5f)]
    public void SetSpawnTime_EqualBounds_ReturnsExactTime(
        float interval)
    {
        // Arrange
        SetField("minimumSpawnTime", interval);
        SetField("maximumSpawnTime", interval);

        // Act
        InvokeMethod("SetTimeUntilNextSpawn");

        // Assert
        Assert.AreEqual(
            interval, GetSpawnTimer(), 0.0001f);
    }

    [TestCase(1f, 5f)]
    [TestCase(0.5f, 2f)]
    [TestCase(5f, 10f)]
    public void SetSpawnTime_StaysWithinBounds(
        float minimum, float maximum)
    {
        // Arrange
        SetField("minimumSpawnTime", minimum);
        SetField("maximumSpawnTime", maximum);

        // Act and Assert
        for (int i = 0; i < 20; i++)
        {
            InvokeMethod("SetTimeUntilNextSpawn");

            Assert.That(
                GetSpawnTimer(),
                Is.InRange(minimum, maximum));
        }
    }

    // Spawn Timer Tests

    [Test]
    public void Update_TimerNotExpired_DoesNotSpawn()
    {
        // Arrange
        SetField(
            "timeUntilNextSpawn",
            Time.deltaTime + 1f);

        // Act
        InvokeMethod("Update");

        // Assert
        Assert.AreEqual(0, pool.CountActive);
    }

    [TestCase(0f)]
    [TestCase(-0.1f)]
    [TestCase(-5f)]
    public void Update_TimerExpired_SpawnsEnemy(
        float timer)
    {
        // Arrange
        SetField("timeUntilNextSpawn", timer);

        // Act
        InvokeMethod("Update");

        // Assert
        Assert.AreEqual(1, pool.CountActive);
    }

    [Test]
    public void Update_AfterSpawning_ResetsTimer()
    {
        // Arrange
        SetField("timeUntilNextSpawn", 0f);

        // Act
        InvokeMethod("Update");

        // Assert
        Assert.AreEqual(
            2f, GetSpawnTimer(), 0.0001f);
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
        InvokeMethod("SpawnEnemy");

        Assert.IsTrue(enemies[0].activeSelf);
    }

    // Object Pool Integration Tests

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

    private float GetSpawnTimer()
    {
        FieldInfo field = typeof(EnemySpawner).GetField(
            "timeUntilNextSpawn",
            BindingFlags.Instance |
            BindingFlags.NonPublic);

        Assert.IsNotNull(field);

        return (float)field.GetValue(spawner);
    }

    private void InvokeMethod(string name)
    {
        MethodInfo method =
            typeof(EnemySpawner).GetMethod(
                name,
                BindingFlags.Instance |
                BindingFlags.NonPublic);

        Assert.IsNotNull(method, "Missing method: " + name);

        method.Invoke(spawner, null);
    }
}
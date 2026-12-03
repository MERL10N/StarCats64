using NUnit.Framework;
using UnityEngine;
using System.Reflection;
using System.Collections.Generic;

public class BoostManagerTest
{
    private GameObject managerObject;
    private GameObject healthPrefab;
    private GameObject speedPrefab;
    private GameObject damagePrefab;

    private BoostManager manager;

    private Random.State originalRandomState;

    private const string Prefix = "UnitTest_BoostManager_";

    [SetUp]
    public void SetUp()
    {
        originalRandomState = Random.state;
        Random.InitState(12345);

        managerObject = new GameObject("TestBoostManager");

        managerObject.transform.position =
            new Vector3(0f, 8f, 0f);

        manager = managerObject.AddComponent<BoostManager>();

        healthPrefab = CreatePrefab("Health");
        speedPrefab = CreatePrefab("Speed");
        damagePrefab = CreatePrefab("Damage");

        manager.healthBoost = healthPrefab;
        manager.speedBoost = speedPrefab;
        manager.dmgBoost = damagePrefab;

        manager.interval = 5f;

        InvokeMethod("Start");
    }

    [TearDown]
    public void TearDown()
    {
        foreach (GameObject obj in GetSpawnedBoosts())
        {
            Object.DestroyImmediate(obj);
        }

        Object.DestroyImmediate(healthPrefab);
        Object.DestroyImmediate(speedPrefab);
        Object.DestroyImmediate(damagePrefab);
        Object.DestroyImmediate(managerObject);

        Random.state = originalRandomState;
    }

    // Initialization Tests

    [TestCase(1f)]
    [TestCase(5f)]
    [TestCase(10f)]
    public void Start_InitializesTimerToConfiguredInterval(
        float interval)
    {
        // Arrange
        manager.interval = interval;

        // Act
        InvokeMethod("Start");

        // Assert
        Assert.AreEqual(interval, GetTimer());
    }

    // Boost Selection Tests

    [Test]
    public void MakeBoost_ReturnsConfiguredBoost()
    {
        // Act
        GameObject result =
            (GameObject)InvokeMethod("makeBoost");

        // Assert
        Assert.Contains(result, new GameObject[]
        {
            healthPrefab,
            speedPrefab,
            damagePrefab
        });
    }

    [TestCase(0)]
    [TestCase(1)]
    [TestCase(2)]
    public void MakeBoost_ReturnsCorrectBoostType(
        int expectedType)
    {
        GameObject[] prefabs =
        {
            healthPrefab,
            speedPrefab,
            damagePrefab
        };

        // Arrange
        Random.State selectionState = Random.state;
        bool found = false;

        for (int i = 0; i < 1000; i++)
        {
            selectionState = Random.state;

            if (Random.Range(0, 3) == expectedType)
            {
                found = true;
                break;
            }
        }

        Assert.IsTrue(found);

        Random.state = selectionState;

        // Act
        GameObject result =
            (GameObject)InvokeMethod("makeBoost");

        // Assert
        Assert.AreSame(prefabs[expectedType], result);
    }

    // Timer Tests

    [Test]
    public void Update_TimerNotExpired_DoesNotSpawn()
    {
        // Arrange
        SetTimer(Time.deltaTime + 1f);

        // Act
        InvokeMethod("Update");

        // Assert
        Assert.AreEqual(0, GetSpawnedBoosts().Count);
    }

    [TestCase(0f)]
    [TestCase(-0.1f)]
    [TestCase(-5f)]
    public void Update_TimerExpired_SpawnsBoost(
        float timer)
    {
        // Arrange
        SetTimer(timer);

        // Act
        InvokeMethod("Update");

        // Assert
        Assert.AreEqual(1, GetSpawnedBoosts().Count);
    }

    [TestCase(1f)]
    [TestCase(5f)]
    [TestCase(10f)]
    public void Update_AfterSpawn_ResetsToConfiguredInterval(
        float interval)
    {
        // Arrange
        manager.interval = interval;
        SetTimer(0f);

        // Act
        InvokeMethod("Update");

        // Assert
        Assert.AreEqual(interval, GetTimer());
    }

    // Spawn Position Tests

    [Test]
    public void SpawnBoost_StaysWithinHorizontalBounds()
    {
        // Act
        for (int i = 0; i < 20; i++)
        {
            SetTimer(0f);
            InvokeMethod("Update");
        }

        List<GameObject> boosts = GetSpawnedBoosts();

        // Assert
        Assert.AreEqual(20, boosts.Count);

        foreach (GameObject obj in boosts)
        {
            Assert.That(
                obj.transform.position.x,
                Is.InRange(-5f, 5f));
        }
    }

    [TestCase(0f)]
    [TestCase(5f)]
    [TestCase(8f)]
    public void SpawnBoost_UsesManagerVerticalPosition(
        float height)
    {
        // Arrange
        managerObject.transform.position =
            new Vector3(0f, height, 0f);

        SetTimer(0f);

        // Act
        InvokeMethod("Update");

        // Assert
        List<GameObject> boosts = GetSpawnedBoosts();

        Assert.AreEqual(1, boosts.Count);

        Assert.AreEqual(
            height,
            boosts[0].transform.position.y,
            0.0001f);
    }

    [Test]
    public void SpawnBoost_UsesDefaultRotation()
    {
        // Arrange
        SetTimer(0f);

        // Act
        InvokeMethod("Update");

        // Assert
        Assert.Less(
            Quaternion.Angle(
                Quaternion.identity,
                GetSpawnedBoosts()[0].transform.rotation),
            0.01f);
    }

    [Test]
    public void SpawnBoost_ActivatesNewBoost()
    {
        // Arrange
        SetTimer(0f);

        // Act
        InvokeMethod("Update");

        // Assert
        Assert.IsTrue(GetSpawnedBoosts()[0].activeSelf);
    }

    // Multiple Spawn Tests

    [TestCase(1)]
    [TestCase(5)]
    [TestCase(10)]
    public void Update_MultipleExpiredTimers_SpawnsCorrectCount(
        int count)
    {
        // Act
        for (int i = 0; i < count; i++)
        {
            SetTimer(0f);
            InvokeMethod("Update");
        }

        // Assert
        Assert.AreEqual(count, GetSpawnedBoosts().Count);
    }

    [Test]
    public void Update_AfterSpawn_DoesNotImmediatelySpawnAgain()
    {
        // Arrange
        manager.interval = Time.deltaTime + 5f;

        SetTimer(0f);
        InvokeMethod("Update");

        // Act
        InvokeMethod("Update");

        // Assert
        Assert.AreEqual(1, GetSpawnedBoosts().Count);
    }

    // Helper Methods

    private GameObject CreatePrefab(string boostName)
    {
        GameObject obj = new GameObject(Prefix + boostName);
        obj.SetActive(false);
        return obj;
    }

    private List<GameObject> GetSpawnedBoosts()
    {
        List<GameObject> result = new List<GameObject>();

        GameObject[] objects =
            Resources.FindObjectsOfTypeAll<GameObject>();

        foreach (GameObject obj in objects)
        {
            if (obj.scene.IsValid() &&
                obj.name.StartsWith(Prefix) &&
                obj.name.EndsWith("(Clone)"))
            {
                result.Add(obj);
            }
        }

        return result;
    }

    private void SetTimer(float value)
    {
        FieldInfo field = typeof(BoostManager).GetField(
            "timer",
            BindingFlags.Instance |
            BindingFlags.NonPublic);

        Assert.IsNotNull(field);
        field.SetValue(manager, value);
    }

    private float GetTimer()
    {
        FieldInfo field = typeof(BoostManager).GetField(
            "timer",
            BindingFlags.Instance |
            BindingFlags.NonPublic);

        Assert.IsNotNull(field);

        return (float)field.GetValue(manager);
    }

    private object InvokeMethod(string name)
    {
        MethodInfo method = typeof(BoostManager).GetMethod(
            name,
            BindingFlags.Instance |
            BindingFlags.NonPublic);

        Assert.IsNotNull(method, "Missing method: " + name);

        return method.Invoke(manager, null);
    }
}
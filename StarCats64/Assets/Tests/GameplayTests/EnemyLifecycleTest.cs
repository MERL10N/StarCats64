using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public class EnemyLifecycleTest
{
    private GameObject enemyObject;
    private Enemy enemy;
    private HealthManager healthManager;
    private StateMachine stateMachine;
    private Rigidbody2D body;

    [SetUp]
    public void SetUp()
    {
        enemyObject = new GameObject("TestEnemy");
        enemyObject.SetActive(false);

        healthManager = enemyObject.AddComponent<HealthManager>();
        stateMachine = enemyObject.AddComponent<StateMachine>();
        body = enemyObject.AddComponent<Rigidbody2D>();
        enemy = enemyObject.AddComponent<Enemy>();

        healthManager.SetMaxHealth(100);

        SetEnemyProperty("healthManager", healthManager);
        SetEnemyProperty("stateMachine", stateMachine);
        SetEnemyField("rb2d", body);
    }

    [TearDown]
    public void TearDown()
    {
        if (enemyObject != null)
        {
            Object.DestroyImmediate(enemyObject);
        }
    }

    [Test]
    public void OnEnable_ResetsHealthAndRigidbodyMotion()
    {
        // Arrange
        healthManager.SetHealth(10);
        body.linearVelocity = new Vector2(3f, -2f);
        body.angularVelocity = 4f;

        // Act
        InvokeEnemyMethod("OnEnable");

        // Assert
        Assert.AreEqual(50, healthManager.GetHealth());
        Assert.AreEqual(Vector2.zero, body.linearVelocity);
        Assert.AreEqual(0f, body.angularVelocity);
    }

    [Test]
    public void OnEnable_ChangesStateToChase()
    {
        // Act
        InvokeEnemyMethod("OnEnable");

        // Assert
        PropertyInfo currentState = typeof(StateMachine).GetProperty(
            "currentState",
            BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.IsNotNull(currentState, "Missing property: currentState");
        Assert.IsInstanceOf<ChaseState>(
            currentState.GetValue(stateMachine));
    }

    private void SetEnemyProperty(string name, object value)
    {
        PropertyInfo property = typeof(Enemy).GetProperty(
            name,
            BindingFlags.Instance | BindingFlags.Public);

        Assert.IsNotNull(property, "Missing property: " + name);
        property.SetValue(enemy, value);
    }

    private void SetEnemyField(string name, object value)
    {
        FieldInfo field = typeof(Enemy).GetField(
            name,
            BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.IsNotNull(field, "Missing field: " + name);
        field.SetValue(enemy, value);
    }

    private void InvokeEnemyMethod(string name)
    {
        MethodInfo method = typeof(Enemy).GetMethod(
            name,
            BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.IsNotNull(method, "Missing method: " + name);
        method.Invoke(enemy, null);
    }
}
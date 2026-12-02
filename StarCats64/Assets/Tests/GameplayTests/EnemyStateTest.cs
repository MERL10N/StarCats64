using NUnit.Framework;
using UnityEngine;
using System.Reflection;

public class EnemyStateTest
{
    private GameObject enemyObject;
    private GameObject targetObject;

    private Enemy enemy;
    private HealthManager healthManager;
    private StateMachine stateMachine;
    private SpriteRenderer spriteRenderer;

    [SetUp]
    public void SetUp()
    {
        enemyObject = new GameObject("TestEnemy");
        targetObject = new GameObject("TestTarget");

        enemy = enemyObject.AddComponent<Enemy>();

        healthManager =
            enemyObject.AddComponent<HealthManager>();

        stateMachine =
            enemyObject.AddComponent<StateMachine>();

        spriteRenderer =
            enemyObject.AddComponent<SpriteRenderer>();

        healthManager.SetMaxHealth(50);
        healthManager.SetHealth(50);

        enemy.target = targetObject.transform;
        enemy.moveSpeed = 0f;

        enemyObject.transform.position = Vector3.zero;

        SetEnemyProperty("HealthManager", healthManager);
        SetEnemyProperty("StateMachine", stateMachine);
        SetEnemyProperty("SpriteRenderer", spriteRenderer);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(enemyObject);
        Object.DestroyImmediate(targetObject);
    }

    // State Entry Tests

    [Test]
    public void ChaseState_Enter_SetsYellowColor()
    {
        // Act
        stateMachine.ChangeState(new ChaseState(enemy));

        // Assert
        Assert.AreEqual(Color.yellow, spriteRenderer.color);
    }

    [Test]
    public void AttackState_Enter_SetsRedColor()
    {
        // Act
        stateMachine.ChangeState(new AttackState(enemy));

        // Assert
        Assert.AreEqual(Color.red, spriteRenderer.color);
    }

    // Chase State Transition Tests

    [TestCase(0f)]
    [TestCase(4.99f)]
    [TestCase(5f)]
    public void ChaseState_TargetInRange_ChangesToAttack(
        float distance)
    {
        // Arrange
        SetTargetDistance(distance);
        stateMachine.ChangeState(new ChaseState(enemy));

        // Act
        stateMachine.Start();

        // Assert
        Assert.IsInstanceOf<AttackState>(GetCurrentState());
    }

    [TestCase(5.01f)]
    [TestCase(10f)]
    [TestCase(20f)]
    public void ChaseState_TargetOutOfRange_RemainsChasing(
        float distance)
    {
        // Arrange
        SetTargetDistance(distance);
        stateMachine.ChangeState(new ChaseState(enemy));

        // Act
        stateMachine.Start();

        // Assert
        Assert.IsInstanceOf<ChaseState>(GetCurrentState());
    }

    // Attack State Transition Tests

    [TestCase(0f)]
    [TestCase(4.99f)]
    [TestCase(5f)]
    public void AttackState_TargetInRange_RemainsAttacking(
        float distance)
    {
        // Arrange
        SetTargetDistance(distance);
        stateMachine.ChangeState(new AttackState(enemy));

        // Act
        stateMachine.Start();

        // Assert
        Assert.IsInstanceOf<AttackState>(GetCurrentState());
    }

    [TestCase(5.01f)]
    [TestCase(10f)]
    [TestCase(20f)]
    public void AttackState_TargetOutOfRange_ChangesToChase(
        float distance)
    {
        // Arrange
        SetTargetDistance(distance);
        stateMachine.ChangeState(new AttackState(enemy));

        // Act
        stateMachine.Start();

        // Assert
        Assert.IsInstanceOf<ChaseState>(GetCurrentState());
    }

    // Missing Target Tests

    [Test]
    public void ChaseState_MissingTarget_RemainsChasing()
    {
        enemy.target = null;
        stateMachine.ChangeState(new ChaseState(enemy));

        stateMachine.Start();

        Assert.IsInstanceOf<ChaseState>(GetCurrentState());
    }

    [Test]
    public void AttackState_MissingTarget_ChangesToChase()
    {
        enemy.target = null;
        stateMachine.ChangeState(new AttackState(enemy));

        stateMachine.Start();

        Assert.IsInstanceOf<ChaseState>(GetCurrentState());
    }

    // Death Transition Tests

    [Test]
    public void ChaseState_ZeroHealth_ChangesToDeath()
    {
        // Arrange
        SetTargetDistance(10f);
        healthManager.SetHealth(0);

        stateMachine.ChangeState(new ChaseState(enemy));

        // Act
        stateMachine.Start();

        // Assert
        Assert.IsInstanceOf<DeathState>(GetCurrentState());
    }

    [Test]
    public void AttackState_ZeroHealth_ChangesToDeath()
    {
        // Arrange
        SetTargetDistance(3f);
        healthManager.SetHealth(0);

        stateMachine.ChangeState(new AttackState(enemy));

        // Act
        stateMachine.Start();

        // Assert
        Assert.IsInstanceOf<DeathState>(GetCurrentState());
    }

    // Complete Transition Cycle

    [Test]
    public void ChaseAttackChase_TransitionsCorrectly()
    {
        // Arrange
        SetTargetDistance(10f);
        stateMachine.ChangeState(new ChaseState(enemy));

        // Act
        SetTargetDistance(3f);
        stateMachine.Start();

        Assert.IsInstanceOf<AttackState>(GetCurrentState());
        Assert.AreEqual(Color.red, spriteRenderer.color);

        SetTargetDistance(10f);
        stateMachine.Start();

        // Assert
        Assert.IsInstanceOf<ChaseState>(GetCurrentState());
        Assert.AreEqual(Color.yellow, spriteRenderer.color);
    }

    // Helper Methods

    private void SetTargetDistance(float distance)
    {
        targetObject.transform.position =
            new Vector3(distance, 0f, 0f);
    }

    private void SetEnemyProperty(string name, object value)
    {
        PropertyInfo property = typeof(Enemy).GetProperty(
            name,
            BindingFlags.Instance | BindingFlags.Public);

        Assert.IsNotNull(property);
        property.SetValue(enemy, value);
    }

    private IState GetCurrentState()
    {
        PropertyInfo property =
            typeof(StateMachine).GetProperty(
                "CurrentState",
                BindingFlags.Instance |
                BindingFlags.NonPublic);

        Assert.IsNotNull(property);

        return (IState)property.GetValue(stateMachine);
    }
}
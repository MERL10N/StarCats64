using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public class EnemyBossTest
{
    private GameObject bossObject;
    private EnemyBoss boss;

    [SetUp]
    public void SetUp()
    {
        bossObject =
            new GameObject("TestBoss");

        bossObject.SetActive(false);

        bossObject.AddComponent<HealthManager>();
        bossObject.AddComponent<StateMachine>();
        bossObject.AddComponent<SpriteRenderer>();

        boss =
            bossObject.AddComponent<EnemyBoss>();

        bossObject.transform.position =
            Vector3.zero;

        SetBossField(
            "patrolSpeed",
            1.5f);

        SetBossField(
            "patrolRange",
            3f);

        InvokeBossMethod("OnEnable");

        bossObject.SetActive(true);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(bossObject);
    }

    // Patrol Tests

    [Test]
    public void OnEnable_StoresCurrentPositionAsPatrolAnchor()
    {
        // Arrange
        Vector3 expectedPosition =
            bossObject.transform.position;

        // Act
        Vector3 anchorPosition =
            (Vector3)GetBossField("anchorPosition");

        // Assert
        Assert.AreEqual(expectedPosition, anchorPosition);
    }

    [Test]
    public void OnEnable_StartsPatrolMovingRight()
    {
        // Arrange
        int expectedDirection = 1;

        // Act
        int patrolDirection =
            (int)GetBossField("patrolDirection");

        // Assert
        Assert.AreEqual(
            expectedDirection,
            patrolDirection);
    }

    [Test]
    public void OnEnable_ResetsRotation()
    {
        // Arrange
        bossObject.transform.rotation =
            Quaternion.Euler(0f, 0f, 45f);

        // Act
        InvokeBossMethod("OnEnable");

        // Assert
        Assert.Less(
            Quaternion.Angle(
                Quaternion.identity,
                bossObject.transform.rotation),
            0.01f);
    }

    [Test]
    public void OnEnable_ResetsWeaponCooldowns()
    {
        // Arrange
        SetBossField(
            "rocketCoolDown",
            4f);

        SetBossField(
            "laserCoolDown",
            8f);

        float expectedRocketTime =
            Time.time + 4f;

        float expectedLaserTime =
            Time.time + 8f;

        // Act
        InvokeBossMethod("OnEnable");

        // Assert
        Assert.AreEqual(
            expectedRocketTime,
            (float)GetBossField("nextRocketTime"),
            0.05f);

        Assert.AreEqual(
            expectedLaserTime,
            (float)GetBossField("nextLaserTime"),
            0.05f);
    }

    [Test]
    public void PatrolHorizontal_MovesTowardRightPatrolLimit()
    {
        // Arrange
        bossObject.transform.position =
            Vector3.zero;

        SetBossField(
            "anchorPosition",
            Vector3.zero);

        SetBossField(
            "patrolDirection",
            1);

        SetBossField(
            "patrolSpeed",
            10f);

        SetBossField(
            "patrolRange",
            3f);

        // Act
        InvokeBossMethod("PatrolHorizontal");

        // Assert
        Assert.Greater(
            bossObject.transform.position.x,
            0f);

        Assert.LessOrEqual(
            bossObject.transform.position.x,
            3f);
    }

    [Test]
    public void PatrolHorizontal_ReversesDirectionAtPatrolLimit()
    {
        // Arrange
        bossObject.transform.position =
            new Vector3(3f, 0f, 0f);

        SetBossField(
            "anchorPosition",
            Vector3.zero);

        SetBossField(
            "patrolDirection",
            1);

        SetBossField(
            "patrolSpeed",
            10f);

        SetBossField(
            "patrolRange",
            3f);

        // Act
        InvokeBossMethod("PatrolHorizontal");

        // Assert
        Assert.AreEqual(
            -1,
            (int)GetBossField("patrolDirection"));
    }

    [Test]
    public void PatrolHorizontal_ReversesDirectionAtLeftPatrolLimit()
    {
        // Arrange
        bossObject.transform.position =
            new Vector3(3f, 4f, 5f);

        SetBossField(
            "anchorPosition",
            new Vector3(5f, 4f, 5f));

        SetBossField(
            "patrolDirection",
            -1);

        SetBossField(
            "patrolRange",
            2f);

        // Act
        InvokeBossMethod("PatrolHorizontal");

        // Assert
        Assert.AreEqual(
            1,
            (int)GetBossField("patrolDirection"));

        Assert.AreEqual(
            3f,
            bossObject.transform.position.x);
    }

    [Test]
    public void PatrolHorizontal_PreservesVerticalPosition()
    {
        // Arrange
        bossObject.transform.position =
            new Vector3(0f, 7f, 2f);

        SetBossField(
            "anchorPosition",
            new Vector3(0f, 7f, 2f));

        SetBossField(
            "patrolDirection",
            1);

        SetBossField(
            "patrolSpeed",
            1.5f);

        SetBossField(
            "patrolRange",
            3f);

        // Act
        InvokeBossMethod("PatrolHorizontal");

        // Assert
        Assert.AreEqual(
            7f,
            bossObject.transform.position.y);

        Assert.AreEqual(
            2f,
            bossObject.transform.position.z);
    }

    [Test]
    public void PatrolHorizontal_ResetsRotation()
    {
        // Arrange
        bossObject.transform.rotation =
            Quaternion.Euler(0f, 0f, 45f);

        // Act
        InvokeBossMethod("PatrolHorizontal");

        // Assert
        Assert.Less(
            Quaternion.Angle(
                Quaternion.identity,
                bossObject.transform.rotation),
            0.01f);
    }

    // Helper Methods

    private void SetBossField(
        string name,
        object value)
    {
        FieldInfo field =
            typeof(EnemyBoss).GetField(
                name,
                BindingFlags.Instance |
                BindingFlags.NonPublic);

        Assert.IsNotNull(field, "Missing field: " + name);

        field.SetValue(boss, value);
    }

    private object GetBossField(string name)
    {
        FieldInfo field =
            typeof(EnemyBoss).GetField(
                name,
                BindingFlags.Instance |
                BindingFlags.NonPublic);

        Assert.IsNotNull(field, "Missing field: " + name);

        return field.GetValue(boss);
    }

    private void InvokeBossMethod(string name)
    {
        MethodInfo method =
            typeof(EnemyBoss).GetMethod(
                name,
                BindingFlags.Instance |
                BindingFlags.NonPublic);

        Assert.IsNotNull(method, "Missing method: " + name);

        method.Invoke(boss, null);
    }
}
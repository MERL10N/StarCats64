using NUnit.Framework;
using UnityEngine;

public class EnemyTest
{
    private GameObject enemyObject;
    private GameObject targetObject;
    private Enemy enemy;

    [SetUp]
    public void SetUp()
    {
        enemyObject = new GameObject("TestEnemy");
        targetObject = new GameObject("TestTarget");

        enemy = enemyObject.AddComponent<Enemy>();

        enemyObject.transform.position = Vector3.zero;
        enemy.target = targetObject.transform;
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(enemyObject);
        Object.DestroyImmediate(targetObject);
    }

    // Distance Tests

    [TestCase(0f, 0f, 0f)]
    [TestCase(3f, 4f, 5f)]
    [TestCase(-3f, -4f, 5f)]
    [TestCase(10f, 0f, 10f)]
    [TestCase(0f, 20f, 20f)]
    public void DistanceToTarget_ReturnsCorrectDistance(
        float x, float y, float expectedDistance)
    {
        // Arrange
        targetObject.transform.position =
            new Vector3(x, y, 0f);

        // Act
        float distance = enemy.DistanceToTarget();

        // Assert
        Assert.AreEqual(
            expectedDistance, distance, 0.0001f);
    }

    [Test]
    public void DistanceToTarget_MissingTarget_ReturnsInfinity()
    {
        // Arrange
        enemy.target = null;

        // Act
        float distance = enemy.DistanceToTarget();

        // Assert
        Assert.IsTrue(float.IsPositiveInfinity(distance));
    }

    // Target Detection Tests

    [TestCase(0f, true)]
    [TestCase(5f, true)]
    [TestCase(9.99f, true)]
    [TestCase(10f, false)]
    [TestCase(10.01f, false)]
    [TestCase(20f, false)]
    public void CanSeeTarget_ChecksDetectionRange(
        float distance, bool expectedResult)
    {
        // Arrange
        targetObject.transform.position =
            new Vector3(distance, 0f, 0f);

        // Act
        bool result = enemy.CanSeeTarget();

        // Assert
        Assert.AreEqual(expectedResult, result);
    }

    [Test]
    public void CanSeeTarget_MissingTarget_ReturnsFalse()
    {
        // Arrange
        enemy.target = null;

        // Act
        bool result = enemy.CanSeeTarget();

        // Assert
        Assert.IsFalse(result);
    }

    // Rotation Tests

    [TestCase(5f, 0f, 90f)]
    [TestCase(0f, 5f, 180f)]
    [TestCase(-5f, 0f, 270f)]
    [TestCase(0f, -5f, 0f)]
    [TestCase(5f, 5f, 135f)]
    public void FaceTarget_RotatesTowardTarget(
        float x, float y, float expectedAngle)
    {
        // Arrange
        targetObject.transform.position =
            new Vector3(x, y, 0f);

        // Act
        enemy.FaceTarget();

        // Assert
        Quaternion expectedRotation =
            Quaternion.Euler(0f, 0f, expectedAngle);

        Assert.Less(
            Quaternion.Angle(
                expectedRotation,
                enemyObject.transform.rotation),
            0.01f);
    }

    [Test]
    public void FaceTarget_MissingTarget_PreservesRotation()
    {
        // Arrange
        enemy.target = null;

        Quaternion originalRotation =
            Quaternion.Euler(0f, 0f, 45f);

        enemyObject.transform.rotation = originalRotation;

        // Act
        enemy.FaceTarget();

        // Assert
        Assert.Less(
            Quaternion.Angle(
                originalRotation,
                enemyObject.transform.rotation),
            0.01f);
    }
}
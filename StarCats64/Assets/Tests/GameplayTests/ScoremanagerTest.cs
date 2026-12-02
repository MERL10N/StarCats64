using NUnit.Framework;
using UnityEngine;
using TMPro;

public class ScoreManagerTest
{
    private GameObject scoreObject;
    private GameObject textObject;
    private ScoreManager scoreManager;

    [SetUp]
    public void SetUp()
    {
        scoreObject = new GameObject("TestScoreManager");
        scoreManager = scoreObject.AddComponent<ScoreManager>();
        scoreManager.score = 0;
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(scoreObject);

        if (textObject != null)
        {
            Object.DestroyImmediate(textObject);
        }
    }

    // Default Score Test

    [Test]
    public void Score_InitiallyZero()
    {
        // Arrange
        ScoreManager freshManager =
            scoreObject.AddComponent<ScoreManager>();

        // Assert
        Assert.AreEqual(0, freshManager.score);
    }

    // Add Score Tests

    [TestCase(0, 10, 10)]
    [TestCase(0, 100, 100)]
    [TestCase(50, 50, 100)]
    [TestCase(50, 0, 50)]
    [TestCase(50, -10, 40)]
    [TestCase(0, -1, -1)]
    public void AddScore_UpdatesScoreCorrectly(
        int initialScore, int points, int expectedScore)
    {
        // Arrange
        scoreManager.score = initialScore;

        // Act
        scoreManager.AddScore(points);

        // Assert
        Assert.AreEqual(expectedScore, scoreManager.score);
    }

    [Test]
    public void AddScore_MultipleCalls_AreCumulative()
    {
        // Act
        scoreManager.AddScore(10);
        scoreManager.AddScore(20);
        scoreManager.AddScore(30);

        // Assert
        Assert.AreEqual(60, scoreManager.score);
    }

    // Reset Score Tests

    [TestCase(0)]
    [TestCase(100)]
    [TestCase(1000)]
    [TestCase(-10)]
    public void ResetScore_SetsScoreToZero(int initialScore)
    {
        // Arrange
        scoreManager.score = initialScore;

        // Act
        scoreManager.ResetScore();

        // Assert
        Assert.AreEqual(0, scoreManager.score);
    }

    [Test]
    public void AddScore_AfterReset_StartsFromZero()
    {
        // Arrange
        scoreManager.AddScore(100);
        scoreManager.ResetScore();

        // Act
        scoreManager.AddScore(25);

        // Assert
        Assert.AreEqual(25, scoreManager.score);
    }

    // UI Tests

    [TestCase(0)]
    [TestCase(10)]
    [TestCase(100)]
    public void AddScore_UpdatesScoreText(int points)
    {
        // Arrange
        CreateScoreText();

        // Act
        scoreManager.AddScore(points);

        // Assert
        Assert.AreEqual(
            "Score: " + points,
            scoreManager.scoreText.text);
    }

    [Test]
    public void ResetScore_UpdatesScoreText()
    {
        // Arrange
        CreateScoreText();
        scoreManager.AddScore(100);

        // Act
        scoreManager.ResetScore();

        // Assert
        Assert.AreEqual(
            "Score: 0", scoreManager.scoreText.text);
    }

    // Missing Dependency Tests

    [Test]
    public void AddScore_WithoutScoreText_DoesNotThrow()
    {
        // Arrange
        scoreManager.scoreText = null;

        // Act and Assert
        Assert.DoesNotThrow(() => scoreManager.AddScore(10));
        Assert.AreEqual(10, scoreManager.score);
    }

    [Test]
    public void ResetScore_WithoutScoreText_DoesNotThrow()
    {
        // Arrange
        scoreManager.scoreText = null;
        scoreManager.score = 100;

        // Act and Assert
        Assert.DoesNotThrow(() => scoreManager.ResetScore());
        Assert.AreEqual(0, scoreManager.score);
    }

    // Helper Method

    private void CreateScoreText()
    {
        textObject = new GameObject("TestScoreText");

        scoreManager.scoreText =
            textObject.AddComponent<TextMeshProUGUI>();
    }
}
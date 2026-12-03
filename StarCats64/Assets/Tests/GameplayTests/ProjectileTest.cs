using NUnit.Framework;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Pool;
using System.Reflection;

public class ProjectileTest
{
    private GameObject projectileObject;
    private GameObject targetObject;
    private GameObject dependencies;

    private HealthManager targetHealth;
    private HealthManager playerHealth;
    private BoxCollider2D targetCollider;

    private ReferenceManager referenceManager;
    private ReferenceManager originalReference;

    private ObjectPool<EnemyProjectile> enemyPool;

    private float originalTimeScale;
    private int releaseCount;

    [SetUp]
    public void SetUp()
    {
        originalTimeScale = Time.timeScale;
        originalReference = ReferenceManager.Instance;

        projectileObject = new GameObject("TestProjectile");
        targetObject = new GameObject("TestTarget");

        targetHealth = targetObject.AddComponent<HealthManager>();
        targetCollider = targetObject.AddComponent<BoxCollider2D>();

        targetHealth.SetMaxHealth(50);
        targetHealth.SetHealth(50);

        // Create required game-over dependencies.

        dependencies = new GameObject("TestDependencies");
        dependencies.SetActive(false);

        referenceManager =
            dependencies.AddComponent<ReferenceManager>();

        LevelManager levelManager =
            dependencies.AddComponent<LevelManager>();

        PauseManager pauseManager =
            dependencies.AddComponent<PauseManager>();

        GameObject rocket = new GameObject("TestRocket");
        rocket.transform.SetParent(dependencies.transform);

        GameObject dialogue = new GameObject("TestDialogue");
        dialogue.transform.SetParent(dependencies.transform);

        GameObject player = new GameObject("TestPlayer");
        player.transform.SetParent(dependencies.transform);

        playerHealth = player.AddComponent<HealthManager>();
        playerHealth.SetMaxHealth(50);
        playerHealth.SetHealth(50);

        pauseManager.rocket = rocket;
        pauseManager.pausedEvent = new UnityEvent();
        pauseManager.resumedEvent = new UnityEvent();

        SetPrivateField(pauseManager, "DialogueBox", dialogue);

        referenceManager.HealthManager = playerHealth;
        referenceManager.LevelManager = levelManager;
        referenceManager.PauseManager = pauseManager;

        SetReferenceInstance(referenceManager);

        InvokeMethod(levelManager, "Awake");

        SetPrivateField(
            targetHealth,
            "referenceManaegr",
            referenceManager);

        releaseCount = 0;
    }

    [TearDown]
    public void TearDown()
    {
        if (enemyPool != null)
        {
            enemyPool.Clear();
            enemyPool = null;
        }

        if (projectileObject != null)
            Object.DestroyImmediate(projectileObject);

        Object.DestroyImmediate(targetObject);
        Object.DestroyImmediate(dependencies);

        SetReferenceInstance(originalReference);
        Time.timeScale = originalTimeScale;
    }

    // Player Projectile Tests

    [TestCase(50, 40)]
    [TestCase(11, 1)]
    [TestCase(10, 0)]
    [TestCase(9, -1)]
    [TestCase(0, -10)]
    public void PlayerProjectile_HitsEnemy_DealsDamage(
        int initialHealth, int expectedHealth)
    {
        // Arrange
        targetObject.tag = "Enemy";
        targetHealth.SetHealth(initialHealth);

        PlayerProjectile projectile = CreatePlayerProjectile();

        // Act
        TriggerCollision(projectile);

        // Assert
        Assert.AreEqual(
            expectedHealth, targetHealth.GetHealth());

        Assert.IsFalse(projectileObject.activeSelf);

        // Enemy damage should not pause the player.
        Assert.AreEqual(1f, Time.timeScale);
    }

    [TestCase(0, 40)]
    [TestCase(2, 38)]
    [TestCase(5, 35)]
    [TestCase(40, 0)]
    public void PlayerProjectile_IncreasedDamage_DealsCorrectDamage(
        int bonusDamage, int expectedHealth)
    {
        // Arrange
        targetObject.tag = "Enemy";

        PlayerProjectile projectile = CreatePlayerProjectile();
        projectile.IncreaseDamage(bonusDamage);

        // Act
        TriggerCollision(projectile);

        // Assert
        Assert.AreEqual(
            expectedHealth, targetHealth.GetHealth());
    }

    [TestCase("Player")]
    [TestCase("Untagged")]
    public void PlayerProjectile_HitsInvalidTarget_DoesNothing(
        string targetTag)
    {
        // Arrange
        targetObject.tag = targetTag;

        PlayerProjectile projectile = CreatePlayerProjectile();

        // Act
        TriggerCollision(projectile);

        // Assert
        Assert.AreEqual(50, targetHealth.GetHealth());
        Assert.IsTrue(projectileObject.activeSelf);
    }

    [Test]
    public void PlayerProjectile_EnemyWithoutHealth_DoesNotThrow()
    {
        // Arrange
        targetObject.tag = "Enemy";
        Object.DestroyImmediate(targetHealth);

        PlayerProjectile projectile = CreatePlayerProjectile();

        // Act and Assert
        Assert.DoesNotThrow(() => TriggerCollision(projectile));
        Assert.IsFalse(projectileObject.activeSelf);
    }

    // Enemy Projectile Tests

    [TestCase(50, 40)]
    [TestCase(11, 1)]
    [TestCase(10, 0)]
    [TestCase(9, -1)]
    [TestCase(0, -10)]
    public void EnemyProjectile_HitsPlayer_DealsDamage(
        int initialHealth, int expectedHealth)
    {
        // Arrange
        targetObject.tag = "Player";
        targetHealth.SetHealth(initialHealth);

        referenceManager.HealthManager = targetHealth;

        EnemyProjectile projectile = CreateEnemyProjectile();

        // Act
        TriggerCollision(projectile);

        // Assert
        Assert.AreEqual(
            expectedHealth, targetHealth.GetHealth());

        Assert.AreEqual(1, releaseCount);
        Assert.AreEqual(1, enemyPool.CountInactive);
        Assert.AreEqual(0, enemyPool.CountActive);
    }

    [TestCase("Enemy")]
    [TestCase("Untagged")]
    public void EnemyProjectile_HitsInvalidTarget_DoesNothing(
        string targetTag)
    {
        // Arrange
        targetObject.tag = targetTag;

        EnemyProjectile projectile = CreateEnemyProjectile();

        // Act
        TriggerCollision(projectile);

        // Assert
        Assert.AreEqual(50, targetHealth.GetHealth());
        Assert.AreEqual(0, releaseCount);
        Assert.AreEqual(1, enemyPool.CountActive);
    }

    [Test]
    public void EnemyProjectile_PlayerWithoutHealth_DoesNotThrow()
    {
        // Arrange
        targetObject.tag = "Player";
        Object.DestroyImmediate(targetHealth);

        EnemyProjectile projectile = CreateEnemyProjectile();

        // Act and Assert
        Assert.DoesNotThrow(() => TriggerCollision(projectile));

        Assert.AreEqual(1, releaseCount);
        Assert.AreEqual(1, enemyPool.CountInactive);
    }

    // Helper Methods

    private PlayerProjectile CreatePlayerProjectile()
    {
        PlayerProjectile projectile =
            projectileObject.AddComponent<PlayerProjectile>();

        InvokeMethod(projectile, "Start");

        return projectile;
    }

    private EnemyProjectile CreateEnemyProjectile()
    {
        // Keep inactive to prevent runtime coroutines
        // from starting during EditMode tests.

        projectileObject.SetActive(false);

        EnemyProjectile projectile =
            projectileObject.AddComponent<EnemyProjectile>();

        enemyPool = new ObjectPool<EnemyProjectile>(
            createFunc: () => projectile,

            actionOnGet: obj => { },

            actionOnRelease: obj =>
            {
                releaseCount++;
                obj.gameObject.SetActive(false);
            },

            actionOnDestroy: obj =>
            {
                if (obj != null)
                    Object.DestroyImmediate(obj.gameObject);
            },

            collectionCheck: true,
            defaultCapacity: 1,
            maxSize: 1
        );

        projectile.bulletPool = enemyPool;

        return enemyPool.Get();
    }

    private void TriggerCollision(MonoBehaviour projectile)
    {
        InvokeMethod(
            projectile,
            "OnTriggerEnter2D",
            targetCollider);
    }

    private void SetPrivateField(
        object target, string name, object value)
    {
        FieldInfo field = target.GetType().GetField(
            name,
            BindingFlags.Instance |
            BindingFlags.NonPublic);

        Assert.IsNotNull(field, "Missing field: " + name);
        field.SetValue(target, value);
    }

    private void InvokeMethod(
        object target, string name, params object[] arguments)
    {
        MethodInfo method = target.GetType().GetMethod(
            name,
            BindingFlags.Instance |
            BindingFlags.NonPublic);

        Assert.IsNotNull(method, "Missing method: " + name);
        method.Invoke(target, arguments);
    }

    private void SetReferenceInstance(
        ReferenceManager instance)
    {
        PropertyInfo property =
            typeof(ReferenceManager).GetProperty(
                "Instance",
                BindingFlags.Static |
                BindingFlags.Public);

        Assert.IsNotNull(property);
        property.SetValue(null, instance);
    }
}
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public class EnemyBossLaserTest
{
    private GameObject laserObject;
    private BoxCollider2D beamCollider;
    private EnemyBossLaser laser;

    [SetUp]
    public void SetUp()
    {
        laserObject = new GameObject("TestBossLaser");
        laserObject.SetActive(false);

        beamCollider = laserObject.AddComponent<BoxCollider2D>();
        laser = laserObject.AddComponent<EnemyBossLaser>();

        SetLaserField("beamCollider", beamCollider);
        SetLaserField("chargeDuration", 0.25f);
        SetLaserField("fireDuration", 0.5f);
        SetLaserField("damage", 25);
    }

    [TearDown]
    public void TearDown()
    {
        if (laserObject != null)
        {
            Object.DestroyImmediate(laserObject);
        }
    }

    [Test]
    public void LaserCycle_EnablesBeamAfterChargeAndDisablesItAfterFiring()
    {
        // Act
        IEnumerator cycle = (IEnumerator)typeof(EnemyBossLaser)
            .GetMethod("LaserCycle", BindingFlags.Instance | BindingFlags.NonPublic)
            .Invoke(laser, null);

        bool hasChargeWait = cycle.MoveNext();
        bool hasFireWait = cycle.MoveNext();
        bool hasFinished = cycle.MoveNext();

        // Assert
        Assert.IsTrue(hasChargeWait);
        Assert.IsTrue(hasFireWait);
        Assert.IsFalse(hasFinished);
        Assert.IsFalse(beamCollider.enabled);
    }

    [Test]
    public void OnDisable_DisablesBeamCollider()
    {
        // Arrange
        beamCollider.enabled = true;

        // Act
        InvokeLaserMethod("OnDisable");

        // Assert
        Assert.IsFalse(beamCollider.enabled);
    }

    [Test]
    public void OnTriggerEnter2D_DamagesPlayerWhenBeamIsActive()
    {
        // Arrange
        GameObject player = new GameObject("TestPlayer");
        player.tag = "Player";

        HealthManager health = player.AddComponent<HealthManager>();
        health.SetMaxHealth(100);
        health.SetHealth(100);

        BoxCollider2D playerCollider = player.AddComponent<BoxCollider2D>();
        beamCollider.enabled = true;

        // Act
        InvokeTrigger(playerCollider);

        // Assert
        Assert.AreEqual(75, health.GetHealth());

        Object.DestroyImmediate(player);
    }

    [Test]
    public void OnTriggerEnter2D_DoesNotDamagePlayerWhenBeamIsInactive()
    {
        // Arrange
        GameObject player = new GameObject("TestPlayer");
        player.tag = "Player";

        HealthManager health = player.AddComponent<HealthManager>();
        health.SetMaxHealth(100);
        health.SetHealth(100);

        BoxCollider2D playerCollider = player.AddComponent<BoxCollider2D>();
        beamCollider.enabled = false;

        // Act
        InvokeTrigger(playerCollider);

        // Assert
        Assert.AreEqual(100, health.GetHealth());

        Object.DestroyImmediate(player);
    }

    private void InvokeTrigger(Collider2D other)
    {
        typeof(EnemyBossLaser)
            .GetMethod("OnTriggerEnter2D", BindingFlags.Instance | BindingFlags.NonPublic)
            .Invoke(laser, new object[] { other });
    }

    private void InvokeLaserMethod(string methodName)
    {
        typeof(EnemyBossLaser)
            .GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic)
            .Invoke(laser, null);
    }

    private void SetLaserField(string name, object value)
    {
        FieldInfo field = typeof(EnemyBossLaser).GetField(
            name,
            BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.IsNotNull(field, "Missing field: " + name);
        field.SetValue(laser, value);
    }
}
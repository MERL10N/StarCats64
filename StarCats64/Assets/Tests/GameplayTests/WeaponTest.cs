using NUnit.Framework;
using UnityEngine;

// Test double for the abstract Weapon class.
public class TestWeapon : Weapon
{
    public int ShotsFired { get; private set; }

    public void AttemptFire()
    {
        Fire();
    }

    protected override void FireWeapon()
    {
        ShotsFired++;
    }

    public void PauseWeapon()
    {
        onPauseTrigger();
    }

    public void ResumeWeapon()
    {
        onResumeTrigger();
    }
}

public class WeaponTest
{
    private GameObject weaponObject;
    private TestWeapon weapon;

    [SetUp]
    public void SetUp()
    {
        weaponObject = new GameObject("TestWeapon");
        weapon = weaponObject.AddComponent<TestWeapon>();

        weapon.fireRate = 5f;
        weapon.hasInfiniteAmmo = false;
        weapon.currentAmmo = 10;
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(weaponObject);
    }

    // Limited Ammunition Tests

    [TestCase(10, 9)]
    [TestCase(2, 1)]
    [TestCase(1, 0)]
    public void Fire_WithAmmo_ConsumesOneAmmo(
        int initialAmmo, int expectedAmmo)
    {
        // Arrange
        weapon.currentAmmo = initialAmmo;

        // Act
        weapon.AttemptFire();

        // Assert
        Assert.AreEqual(expectedAmmo, weapon.currentAmmo);
        Assert.AreEqual(1, weapon.ShotsFired);
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void Fire_WithoutAmmo_DoesNotFire(int ammo)
    {
        // Arrange
        weapon.currentAmmo = ammo;

        // Act
        weapon.AttemptFire();

        // Assert
        Assert.AreEqual(0, weapon.ShotsFired);
        Assert.AreEqual(ammo, weapon.currentAmmo);
    }

    // Infinite Ammunition Tests

    [TestCase(0)]
    [TestCase(1)]
    [TestCase(10)]
    public void Fire_WithInfiniteAmmo_DoesNotConsumeAmmo(
        int initialAmmo)
    {
        // Arrange
        weapon.hasInfiniteAmmo = true;
        weapon.currentAmmo = initialAmmo;

        // Act
        weapon.AttemptFire();

        // Assert
        Assert.AreEqual(1, weapon.ShotsFired);
        Assert.AreEqual(initialAmmo, weapon.currentAmmo);
    }

    // Cooldown Test

    [Test]
    public void Fire_DuringCooldown_PreventsSecondShot()
    {
        // Arrange
        weapon.currentAmmo = 10;

        // Act
        weapon.AttemptFire();
        weapon.AttemptFire();

        // Assert
        Assert.AreEqual(1, weapon.ShotsFired);
        Assert.AreEqual(9, weapon.currentAmmo);
    }

    // Pause and Resume Tests

    [Test]
    public void Pause_DeactivatesWeapon()
    {
        // Act
        weapon.PauseWeapon();

        // Assert
        Assert.IsFalse(weaponObject.activeSelf);
    }

    [Test]
    public void Resume_ReactivatesWeapon()
    {
        // Arrange
        weapon.PauseWeapon();

        // Act
        weapon.ResumeWeapon();

        // Assert
        Assert.IsTrue(weaponObject.activeSelf);
    }
}
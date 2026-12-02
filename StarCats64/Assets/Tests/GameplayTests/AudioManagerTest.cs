using NUnit.Framework;
using UnityEngine;

public class AudioManagerTest
{
    private GameObject audioObject;
    private AudioManager audioManager;
    private AudioManager originalInstance;

    private AudioSource musicSource;
    private AudioSource sfxSource;
    private AudioClip testClip;

    [SetUp]
    public void SetUp()
    {
        originalInstance = AudioManager.Instance;

        audioObject = new GameObject("TestAudioManager");
        audioObject.SetActive(false);

        audioManager =
            audioObject.AddComponent<AudioManager>();

        musicSource =
            audioObject.AddComponent<AudioSource>();

        sfxSource =
            audioObject.AddComponent<AudioSource>();

        audioManager.musicSource = musicSource;
        audioManager.sfxSource = sfxSource;

        musicSource.volume = 0.5f;
        sfxSource.volume = 0.5f;

        testClip = AudioClip.Create(
            "TestClip", 4410, 1, 44100, false);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(audioObject);
        Object.DestroyImmediate(testClip);

        AudioManager.Instance = originalInstance;
    }

    // Music Volume Tests

    [TestCase(-1f, 0f)]
    [TestCase(-0.01f, 0f)]
    [TestCase(0f, 0f)]
    [TestCase(0.01f, 0.01f)]
    [TestCase(0.5f, 0.5f)]
    [TestCase(0.99f, 0.99f)]
    [TestCase(1f, 1f)]
    [TestCase(1.01f, 1f)]
    [TestCase(2f, 1f)]
    public void SetMusicVolume_EnforcesBounds(
        float volume, float expected)
    {
        // Act
        audioManager.SetMusicVolume(volume);

        // Assert
        Assert.AreEqual(
            expected, musicSource.volume, 0.0001f);
    }

    // Sound Effect Volume Tests

    [TestCase(-1f, 0f)]
    [TestCase(-0.01f, 0f)]
    [TestCase(0f, 0f)]
    [TestCase(0.01f, 0.01f)]
    [TestCase(0.5f, 0.5f)]
    [TestCase(0.99f, 0.99f)]
    [TestCase(1f, 1f)]
    [TestCase(1.01f, 1f)]
    [TestCase(2f, 1f)]
    public void SetSFXVolume_EnforcesBounds(
        float volume, float expected)
    {
        // Act
        audioManager.SetSFXVolume(volume);

        // Assert
        Assert.AreEqual(
            expected, sfxSource.volume, 0.0001f);
    }

    [Test]
    public void SetMusicVolume_DoesNotChangeSFXVolume()
    {
        audioManager.SetMusicVolume(0.8f);

        Assert.AreEqual(0.5f, sfxSource.volume);
    }

    [Test]
    public void SetSFXVolume_DoesNotChangeMusicVolume()
    {
        audioManager.SetSFXVolume(0.8f);

        Assert.AreEqual(0.5f, musicSource.volume);
    }

    // Missing Dependency Tests

    [Test]
    public void SetMusicVolume_MissingSource_DoesNotThrow()
    {
        audioManager.musicSource = null;

        Assert.DoesNotThrow(
            () => audioManager.SetMusicVolume(0.5f));
    }

    [Test]
    public void SetSFXVolume_MissingSource_DoesNotThrow()
    {
        audioManager.sfxSource = null;

        Assert.DoesNotThrow(
            () => audioManager.SetSFXVolume(0.5f));
    }

    [Test]
    public void PlayMusic_MissingClip_DoesNotThrow()
    {
        Assert.DoesNotThrow(
            () => audioManager.PlayMusic(null));
    }

    [Test]
    public void PlayMusic_MissingSource_DoesNotThrow()
    {
        audioManager.musicSource = null;

        Assert.DoesNotThrow(
            () => audioManager.PlayMusic(testClip));
    }

    [Test]
    public void PlaySFX_MissingClip_DoesNotThrow()
    {
        Assert.DoesNotThrow(
            () => audioManager.PlaySFX(null));
    }

    [Test]
    public void PlaySFX_MissingSource_DoesNotThrow()
    {
        audioManager.sfxSource = null;

        Assert.DoesNotThrow(
            () => audioManager.PlaySFX(testClip));
    }

    [Test]
    public void StopMusic_MissingSource_DoesNotThrow()
    {
        audioManager.musicSource = null;

        Assert.DoesNotThrow(
            () => audioManager.StopMusic());
    }
}
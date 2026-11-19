using UnityEngine;
using UnityEngine.InputSystem;

public class AudioTester : MonoBehaviour
{
    public AudioClip backgroundMusic;
    public AudioClip shootingSounds;

    void Start()
    {
        
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMusic(backgroundMusic);
        }
    }

    void Update()
    {
        if (AudioManager.Instance == null ||
            Keyboard.current == null)
            return;

        if (Keyboard.current.xKey.wasPressedThisFrame)
        {
            AudioManager.Instance.StopMusic();
        }
    }
}
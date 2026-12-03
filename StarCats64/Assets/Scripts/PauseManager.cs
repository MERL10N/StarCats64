
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Events;

public class PauseManager : MonoBehaviour
{   
    public GameObject pauseMenu;
    public GameObject rocket;
    public UnityEvent pausedEvent;
    public UnityEvent resumedEvent;

    [SerializeField] private GameObject DialogueBox;

    private bool isPaused = false;

    [Header("Audio")]
    [SerializeField] private AudioClip buttonSound;

    private void PlayButtonSound()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(buttonSound);
        }
    }
    void Start()
    {
        Time.timeScale = 1f;
        pauseMenu.SetActive(false);

        pausedEvent = new UnityEvent();
        resumedEvent = new UnityEvent();
    }
    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }
    public void PauseGame()
    {
        PlayButtonSound();
        isPaused = true;
        Time.timeScale = 0f;
        pauseMenu.SetActive(true);
        rocket.SetActive(false);
        DialogueBox.SetActive(false);

        pausedEvent.Invoke();
    }
    public void ResumeGame()
    {
        PlayButtonSound();
        isPaused = false;
        Time.timeScale = 1f;
        pauseMenu.SetActive(false);
        rocket.SetActive(true);

        resumedEvent.Invoke();
    }
    public void RestartGame()
    {
        PlayButtonSound();
        Time.timeScale = 1f;
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }
    void OnDisable()
    {
        Time.timeScale = 1f;
    }
}
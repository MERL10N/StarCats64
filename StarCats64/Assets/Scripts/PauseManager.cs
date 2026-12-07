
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
            if (isPaused) { 
                ResumeGame();
                pauseMenu.SetActive(false);
            }

            else
            {
                PauseGame();
                pauseMenu.SetActive(true);
            }   
        }
    }
    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
       
        rocket.SetActive(false);
        DialogueBox.SetActive(false);
        pausedEvent.Invoke();
    }
    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        rocket.SetActive(true);
        if (pauseMenu != null && pauseMenu.activeSelf == true) pauseMenu.SetActive(false);
        resumedEvent.Invoke();
    }
    public void RestartGame()
    {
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

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    public HealthManager playerHealth;
    public Image healthFill;
    private ReferenceManager referenceManager;
    private PauseManager pauseManager;
    UnityEvent pausedEvent;
    UnityEvent resumedEvent;

    private void Start()
    {
        referenceManager = ReferenceManager.Instance;
        pauseManager = referenceManager.PauseManager;
        pausedEvent = pauseManager.pausedEvent;
        resumedEvent = pauseManager.resumedEvent;
        pausedEvent.AddListener(OnPauseTriggered);
        resumedEvent.AddListener(OnResumeTriggered);
    }

    void Update()
    {
        if (playerHealth == null || healthFill == null)
            return;

        float maxHealth = Mathf.Max(1, playerHealth.GetMaxHealth());
        float currentHealth = playerHealth.GetHealth();

        healthFill.fillAmount = currentHealth / maxHealth;
    }

    private void OnPauseTriggered()
    {
        healthFill.enabled = false;
    }

    private void OnResumeTriggered()
    {
        healthFill.enabled = true;
    }


}


using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    public HealthManager playerHealth;
    public Image healthFill;

    void Update()
    {
        if (playerHealth == null || healthFill == null)
            return;

        float maxHealth = Mathf.Max(1, playerHealth.maxHealth);
        float currentHealth = playerHealth.GetHealth();

        healthFill.fillAmount = currentHealth / maxHealth;
    }
}

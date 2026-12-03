using UnityEngine;

public class HealthManager : MonoBehaviour
{
    public int health;
    public int maxHealth;

    [Header("Audio")]
    [SerializeField] private bool enablePlayerSounds = false;
    [SerializeField] private AudioClip damageSound;
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private AudioClip healingSound;
    [SerializeField] private AudioClip gameOverSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        maxHealth = 50;
        health = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void TakeDamage(int damage)
    {
        int previousHealth = health;

        health -= damage;
        if (health < 0) health = 0;

        if (enablePlayerSounds && AudioManager.Instance != null)
        {
            if (previousHealth > 0 && health == 0)
            {
                AudioManager.Instance.StopMusic();
                AudioManager.Instance.PlaySFX(gameOverSound);
                AudioManager.Instance.PlaySFX(deathSound);
            }
            else if (health < previousHealth)
            {
                AudioManager.Instance.PlaySFX(damageSound);
            }
        }
    }

    public void RestoreHealth(int amt)
    {
        int previousHealth = health;

        health += amt;
        if (health > maxHealth) health = maxHealth;

        if (enablePlayerSounds && health > previousHealth
            && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(healingSound);
        }
    }

    public bool HasHealth()
    {
        return health > 0;
    }

    public int GetHealth()
    {
        return health;
    }

    public void SetHealth(int amt)
    {
        health = amt;
        if (health > maxHealth) health = maxHealth;
        else if (health < 0) health = 0;
    }

    public void SetMaxHealth(int amt)
    {
        maxHealth = amt;
    }
}

using UnityEngine;

public class HealthManager : MonoBehaviour
{
    [SerializeField] int health;
    [SerializeField] int maxHealth;

    private ReferenceManager referenceManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = maxHealth;
        referenceManager = ReferenceManager.Instance;
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        if (gameObject.name == "Ship") referenceManager.ScoreManager.DecreaseScore(1);
        if (health <= 0)
        {
            referenceManager.LevelManager.CheckGameOver();
        }
    }

    public void RestoreHealth(int amt)
    {
        health += amt;
        if (health > maxHealth) health = maxHealth;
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

    public int GetMaxHealth()
    {
        return maxHealth;
    }
    public void SetMaxHealth(int amt)
    {
        maxHealth = amt;
    }
}

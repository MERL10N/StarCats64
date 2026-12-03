using UnityEngine;

public class ShieldManager : MonoBehaviour
{
    [SerializeField] int shield;
    [SerializeField] int maxShield;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        shield = maxShield;
    }
    public void TakeDamage(int damage)
    {
        shield -= damage;
        if (shield < 0) shield = 0;
    }

    public bool HasShield()
    {
        return shield > 0;
    }

    public int GetShield()
    {
        return shield;
    }

    public void SetShield(int amt)
    {
        shield = amt;
        if (shield > maxShield) 
            shield = maxShield;
        else if (shield < 0) 
            shield = 0;
    }

    public int GetMaxShield()
    {
        return maxShield;
    }
    public void SetMaxShield(int amt)
    {
        maxShield = amt;
    }

    public void RemoveShield()
    {
        Destroy(gameObject);
    }
}
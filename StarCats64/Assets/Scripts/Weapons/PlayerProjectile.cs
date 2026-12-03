using UnityEngine;
using UnityEngine.Pool;

public class PlayerProjectile : MonoBehaviour
{
    private int damage;
    public IObjectPool<GameObject> BulletPool { get; set; }

    public void IncreaseDamage(int damage)
    {
        this.damage += damage;
    }

    private void Start()
    {
        damage = 10;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            if (BulletPool != null)
            {
                BulletPool.Release(gameObject);
            }
            else
            {
                gameObject.SetActive(false);
            }
            
            var enemyHealth = other.GetComponent<HealthManager>();
            if (enemyHealth)
            {
                enemyHealth.TakeDamage(damage);
            }  
        }
        else if (other.CompareTag("Boss"))
        {
            if (BulletPool != null)
            {
                BulletPool.Release(gameObject);
            }
            else
            {
                gameObject.SetActive(false);
            }
            
            var bossHealth = other.GetComponent<HealthManager>();
            if (bossHealth)
            {
                bossHealth.TakeDamage(damage);
            }
        }
        else if (other.CompareTag("Shield"))
        {
            if (BulletPool != null)
            {
                BulletPool.Release(gameObject);
            }
            else
            {
                gameObject.SetActive(false);
            }
            var bossShield = other.GetComponent<ShieldManager>();
            if (bossShield)
            {
                bossShield.TakeDamage(damage);

                if (bossShield.GetShield() == 0)
                {
                    bossShield.RemoveShield();
                }
            }
        }
    }
}

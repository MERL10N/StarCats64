using UnityEngine;
using UnityEngine.Pool;

public class PlayerProjectile : MonoBehaviour
{
    public IObjectPool<GameObject> BulletPool { get; set; }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Debug.Log("Bullet hit enemy");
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
                enemyHealth.TakeDamage(10);
            }  
        }
    }
}

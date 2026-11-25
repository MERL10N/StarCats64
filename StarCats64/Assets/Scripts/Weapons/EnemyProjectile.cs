using UnityEngine;
using UnityEngine.Pool;

public class EnemyProjectile : MonoBehaviour
{
    public IObjectPool<GameObject> bulletPool { get; set; }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (bulletPool != null)
            {
                bulletPool.Release(gameObject);
            }
            else
            {
                gameObject.SetActive(false);
            }
            HealthManager playerHealth = other.GetComponent<HealthManager>();
            if (playerHealth)
            {
                playerHealth.TakeDamage(10);
            }  
        }
    }
}

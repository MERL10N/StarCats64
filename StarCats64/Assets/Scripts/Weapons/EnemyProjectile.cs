using UnityEngine;
using UnityEngine.Pool;

public class EnemyProjectile : MonoBehaviour
{
    public IObjectPool<GameObject> BulletPool { get; set; }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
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
            HealthManager playerHealth = other.GetComponent<HealthManager>();
            if (playerHealth)
            {
                playerHealth.TakeDamage(10);
            }  
        }
    }
}

using UnityEngine;
using UnityEngine.Pool;

public class RocketProjectile : MonoBehaviour
{
    [SerializeField]
    private int damage = 100;
    public IObjectPool<GameObject> rocketPool { get; set; }
    public GameObject explosionPrefab  { get; set; }
    private bool hasExploded;
    
    private void OnEnable()
    {
        hasExploded = false;
    }

    public void Explode()
    {
        if (hasExploded || !gameObject.activeSelf)
            return;
        hasExploded = true;

        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, transform.position, transform.rotation);
        }

        if (rocketPool != null)
        {
            rocketPool.Release(gameObject);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Enemy")) 
            return;
            
        var enemyHealth = other.GetComponent<HealthManager>();
        if (enemyHealth)
        {
            enemyHealth.TakeDamage(damage);
        }
        Explode();
    }
}
using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

public class EnemyProjectile : MonoBehaviour
{
    public IObjectPool<GameObject> bulletPool { get; set; }
    [SerializeField] private float projectileLifetime = 2f;

    private Rigidbody2D rb2d;
    private Coroutine despawnRoutine;
    private bool hasBeenReleased;
    private void Awake()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        hasBeenReleased = false;
        despawnRoutine = StartCoroutine(ReleaseAfterTime());
    }

    private void OnDisable()
    {
        if (despawnRoutine != null)
        {
            StopCoroutine(despawnRoutine);
            despawnRoutine = null;
        }

        if (rb2d != null)
        {
            rb2d.linearVelocity = Vector2.zero;
            rb2d.angularVelocity = 0;
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            HealthManager playerHealth = other.GetComponent<HealthManager>();
            if (playerHealth)
            {
                playerHealth.TakeDamage(10);
            }  
            ReturnToPool();
        }
    }
    private IEnumerator ReleaseAfterTime()
    {
        yield return new WaitForSeconds(projectileLifetime);
        ReturnToPool();
    }

    private void ReturnToPool()
    {
        if (hasBeenReleased)
            return;
        
        hasBeenReleased = true;
        
        if (bulletPool != null)
        {
            bulletPool.Release(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}

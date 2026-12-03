using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

public class EnemyBossLaser : MonoBehaviour
{
    [SerializeField] private BoxCollider2D beamCollider;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float chargeDuration;
    [SerializeField] private float fireDuration;
    [SerializeField] private int damage = 100;

    private Coroutine cycleCoroutine;

    private void Awake()
    {
        if (beamCollider == null)
        {
            beamCollider = GetComponent<BoxCollider2D>();
        }
    }

    private void OnEnable()
    {
        if (beamCollider != null)
        {
            beamCollider.enabled = false;
        }

        if (cycleCoroutine != null)
        {
            StopCoroutine(cycleCoroutine);
        }
        cycleCoroutine = StartCoroutine(LaserCycle());
    }
    
    private void OnDisable()
    {
        if (cycleCoroutine != null)
        {
            StopCoroutine(cycleCoroutine);
            cycleCoroutine = null;
        }

        if (beamCollider != null)
        {
            beamCollider.enabled = false;
        }
    }

    private IEnumerator LaserCycle()
    {
        yield return new WaitForSeconds(chargeDuration);
        
        if (beamCollider != null)
        {
            beamCollider.enabled = true;
        }
        
        yield return new WaitForSeconds(fireDuration);
        
        if (beamCollider != null)
        {
            beamCollider.enabled = false;
        }

        cycleCoroutine = null;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (beamCollider == null || !beamCollider.enabled)
            return;

        if (other.CompareTag("Player"))
        {
            var playerHealth = other.GetComponentInParent<HealthManager>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
            Debug.Log("Player Health: " + playerHealth.GetHealth());
        }
    }
}

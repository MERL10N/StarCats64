using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.AI;
using UnityEngine.Pool;

public class Enemy : MonoBehaviour
{
    public StateMachine StateMachine { get; private set; }
    public SpriteRenderer SpriteRenderer { get; private set; }
    
    public Transform target;
    
    public float moveSpeed = 0.2f;
    public float angleOfRotation = 30f;

    private ReferenceManager referenceManager;
    private UnityEvent PauseEvent;
    private UnityEvent ResumeEvent;



    public HealthManager HealthManager { get; private set; }
        
    [Header("Shooting")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private Transform firePoint2;
    [SerializeField] private float fireRate = 1;
    [SerializeField] private float nextFireTime = 0f;
    [SerializeField] private float projectileSpeed = 15f;
    [SerializeField] private float projectileLifetime = 2f;

    private ObjectPool<GameObject> bulletPool;
    
    [SerializeField] 
    private GameObject spriteExplosionPrefab;

    
    private void Start()
    {
        referenceManager = ReferenceManager.Instance;
        PauseEvent = referenceManager.PauseManager.pausedEvent;
        ResumeEvent = referenceManager.PauseManager.resumedEvent;
        PauseEvent.AddListener(onPauseTrigger);
        ResumeEvent.AddListener(onResumeTrigger);

        SpriteRenderer = GetComponent<SpriteRenderer>();
        StateMachine = gameObject.AddComponent<StateMachine>();
        StateMachine.ChangeState(new IdleState(this));
        HealthManager = GetComponent<HealthManager>();
        
        bulletPool = new ObjectPool<GameObject>(
            createFunc: () =>
            {
                GameObject obj = Instantiate(bulletPrefab);
                
                EnemyProjectile proj = obj.GetComponent<EnemyProjectile>();
                if (proj)
                {
                    proj.BulletPool = bulletPool;
                }

                return obj;
            },
            actionOnGet: (obj) =>
            {
                obj.SetActive(true);
            },
            actionOnRelease: (obj) => obj.SetActive(false),
            actionOnDestroy: Destroy,
            collectionCheck: false,
            defaultCapacity: 20,
            maxSize: 100
        );
    }

    private void Update()
    {
        StateMachine.Update();
        Debug.Log("Enemy Health: " + HealthManager.health);
    }

    public bool CanSeeTarget() => DistanceToTarget() < 10f;
    public float DistanceToTarget() => target ? Vector3.Distance(transform.position, target.position) : Mathf.Infinity;

    // ReSharper disable Unity.PerformanceAnalysis
    public void Shoot()
    {
        if (bulletPrefab && firePoint && firePoint2)
        {
            if (Time.time >= nextFireTime)
            {
                GameObject projectile = bulletPool.Get();
                GameObject projectile2 = bulletPool.Get();
                
                projectile.transform.position = firePoint.position;
                projectile.transform.rotation = firePoint.rotation;
                
                projectile2.transform.position = firePoint2.position;
                projectile2.transform.rotation = firePoint2.rotation;
                
                Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();
                Rigidbody2D rb2 = projectile2.GetComponent<Rigidbody2D>();

                if (rb && rb2)
                {
                    rb.linearVelocity = -firePoint.up * projectileSpeed;
                    
                    rb2.linearVelocity = -firePoint2.up * projectileSpeed;
                }

                nextFireTime = Time.time + 1f / fireRate;

                StartCoroutine(ReleaseAfterTime(projectile, projectileLifetime));
                StartCoroutine(ReleaseAfterTime(projectile2, projectileLifetime));
            }
        }
    }
    
    private IEnumerator ReleaseAfterTime(GameObject projectile, float time)
    {
        yield return new WaitForSeconds(time);
        if (projectile.activeSelf)
        {
            bulletPool.Release(projectile);
        }
    }
    
    public void FaceTarget()
    {
        if (!target) return;
        Vector3 direction = target.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle + 90f);
    }

    private void onPauseTrigger()
    {
        gameObject.SetActive(false);
    }

    private void onResumeTrigger()
    {
        gameObject.SetActive(true);

    }

    public void Dies()
    {
        if (spriteExplosionPrefab)
        {
            Instantiate(spriteExplosionPrefab, transform.position, transform.rotation);
        }
        Destroy(gameObject);
    }
}
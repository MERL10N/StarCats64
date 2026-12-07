using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

public class EnemyBoss : Enemy
{
    [Header("Patrol")]
    [SerializeField]
    private float patrolSpeed = 1.5f;

    [SerializeField] 
    private float patrolRange = 3.0f;
    
    private Vector3 anchorPosition;
    private int patrolDirection = 1;

    [Header("Boss Weapon")] 
    [SerializeField] private Transform[] rocketFirePoints;
    [SerializeField] private float rocketCoolDown = 3.0f;
    [SerializeField] private float rocketSpeed = 3.0f;
    [SerializeField] private float rocketLifeTime = 5.0f;
    [SerializeField] private GameObject bossRocketPrefab;
    [SerializeField] private GameObject explosionPrefab;
    
    [SerializeField] private Transform laserFirePoint;
    [SerializeField] private float laserCoolDown = 10f;
    [SerializeField] private GameObject bossLaserPrefab;

    private float nextRocketTime;
    private float nextLaserTime;
    
    private ObjectPool<GameObject> bossLaserPool;
    private ObjectPool<GameObject> bossRocketPool;

    private new HealthManager healthManager;

    protected override void Start()
    {
        base.Start();
        
        bossRocketPool = CreateProjectilePool(bossRocketPrefab, 10, 40);
        bossLaserPool = CreateProjectilePool(bossLaserPrefab, 1, 2);
        healthManager = GetComponent<HealthManager>();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        
        anchorPosition = transform.position;
        transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        patrolDirection = 1;
        nextRocketTime = Time.time + rocketCoolDown;
        nextLaserTime = Time.time + laserCoolDown;
    }

    protected override void Update()
    {
        PatrolHorizontal();
        HandleWeapons();

        if (healthManager.GetHealth() <= 0)
        {
            Dies();
        }
    }

    private void PatrolHorizontal()
    {
        float targetX = anchorPosition.x + patrolDirection * patrolRange;
        float nextX   = Mathf.MoveTowards(transform.position.x, targetX, patrolSpeed * Time.deltaTime);
        transform.position = new Vector3(nextX, transform.position.y, transform.position.z);
        transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        
        if (Mathf.Approximately(transform.position.x, targetX))
        {
            patrolDirection *= -1;
        }
    }

    private void HandleWeapons()
    {
        if (Time.time > nextRocketTime)
        {
            FireRocket();
            nextRocketTime = Time.time + rocketCoolDown;
        }

        if (Time.time > nextLaserTime)
        {
            FireLaser();
            nextLaserTime = Time.time + laserCoolDown;
        }
    }

    private void FireRocket()
    {
        if (bossRocketPool == null || rocketFirePoints == null)
            return;
        
        foreach(Transform firePoint in rocketFirePoints)
        {
            if (!firePoint)
                continue;
            
            GameObject rocket = bossRocketPool.Get();
            rocket.transform.SetPositionAndRotation(firePoint.position, firePoint.rotation);

            if (rocket.TryGetComponent(out Rigidbody2D rb2d))
            {
                rb2d.linearVelocity = -firePoint.up * rocketSpeed;
            }

            StartCoroutine(ExplodeRoutine(rocket, 2f));
        }
    }
    
    private void FireLaser()
    {
        if (bossLaserPool == null || laserFirePoint == null)
            return;

        GameObject cannonEffect = bossLaserPool.Get();
        cannonEffect.transform.SetParent(laserFirePoint, worldPositionStays: true);
        cannonEffect.transform.SetLocalPositionAndRotation(
            Vector3.zero,
            Quaternion.Euler(0f, 0f, -90f)
        );
        cannonEffect.transform.localScale = new Vector3(100f, 100f, 0f);

        if (cannonEffect.TryGetComponent(out Rigidbody2D rb))
        {
            rb.linearVelocity = Vector2.zero;
        }

        StartCoroutine(ReleaseLaserAfterDuration(cannonEffect, 2.5f));
    }


    private IEnumerator ReleaseLaserAfterDuration(GameObject cannonEffect, float duration)
    {
        yield return new WaitForSeconds(duration);

        if (cannonEffect == null)
            yield break;

        if (cannonEffect.transform.parent == laserFirePoint)
        {
            cannonEffect.transform.SetParent(null);
        }

        if (cannonEffect.activeSelf && bossLaserPool != null)
        {
            bossLaserPool.Release(cannonEffect);
        }
    }

    
    private IEnumerator ExplodeRoutine(GameObject rocket, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (rocket == null || !rocket.activeSelf) 
            yield break;
        if (rocket.TryGetComponent(out EnemyRocket proj))
        {
            proj.Explode();
        }
        else
        {
            bossRocketPool.Release(rocket);
        }
    }

    private ObjectPool<GameObject> CreateProjectilePool(GameObject prefab, int defaultCap, int maxCap)
    {
        ObjectPool<GameObject> pool = null;
        pool = new ObjectPool<GameObject>(
            createFunc: () =>
            {
                GameObject obj = Instantiate(prefab);
                if (obj.TryGetComponent(out EnemyRocket enemyRocket))
                {
                    enemyRocket.rocketPool = pool;
                    enemyRocket.explosionPrefab = explosionPrefab;
                }
                return obj;
            },
            actionOnGet: (obj) => obj.SetActive(true),
            actionOnRelease: (obj) => obj.SetActive(false),
            actionOnDestroy: DestroyImmediate,
            collectionCheck: false,
            defaultCapacity: defaultCap,
            maxSize: maxCap
        );
        return pool;
    }

    public override void Dies()
    {
        referenceManager.LevelManager.BossDefeated();
        Destroy(gameObject);
        
        if (spriteExplosionPrefab)
        {
            Instantiate(spriteExplosionPrefab, transform.position, transform.rotation);
        }
    }
}

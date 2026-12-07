using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Pool;

public class Enemy : MonoBehaviour
{
    public StateMachine stateMachine { get; protected set; }
    public SpriteRenderer spriteRenderer { get; protected set; }

    public Transform target;

    public float moveSpeed = 0.2f;
    public float angleOfRotation = 30f;

    public HealthManager healthManager { get; protected set; }

    protected IObjectPool<GameObject> enemyPool;
    protected ReferenceManager referenceManager;
    protected AudioManager audioManager;
    protected ScoreManager scoreManager;
    protected EnemySpawner spawner;
    protected bool hasBeenReleased;
    private Rigidbody2D rb2d;

    [Header("Shooting")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private Transform firePoint2;
    [SerializeField] private float fireRate = 1f;
    [SerializeField] private float nextFireTime = 0f;
    [SerializeField] private float projectileSpeed = 15f;
    [SerializeField] private float projectileLifetime = 2f;

    private static ObjectPool<EnemyProjectile> sharedBulletPool;

    private UnityEvent clearEnemy;
    [SerializeField] protected GameObject spriteExplosionPrefab;

    public void SetPool(ObjectPool<GameObject> pool)
    {
        enemyPool = pool;
    }

    public void SetSpawner(EnemySpawner enemySpawner)
    {
        spawner = enemySpawner;
    }

    protected virtual void Awake()
    {
        referenceManager = ReferenceManager.Instance;
        rb2d = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        healthManager = GetComponent<HealthManager>();
        stateMachine = GetComponent<StateMachine>() ?? gameObject.AddComponent<StateMachine>();
        clearEnemy = referenceManager.LevelManager.resetEnemies;
        clearEnemy.AddListener(Dies);

    }

    protected virtual void OnEnable()
    {
        hasBeenReleased = false;
        nextFireTime = Time.time + 0.5f;

        if (rb2d != null)
        {
            rb2d.linearVelocity = Vector2.zero;
            rb2d.angularVelocity = 0f;
        }

        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                target = player.transform;
            }
        }

        healthManager?.SetHealth(50);
        if (stateMachine != null)
        {
            stateMachine.ChangeState(new ChaseState(this));
        }
    }

    protected virtual void Start()
    {
        referenceManager = ReferenceManager.Instance;
        if (referenceManager != null)
        {
            scoreManager = referenceManager.ScoreManager;
        }

        if (sharedBulletPool == null)
        {
            sharedBulletPool = new ObjectPool<EnemyProjectile>(
                createFunc: () =>
                {
                    GameObject obj = Instantiate(bulletPrefab);
                    EnemyProjectile proj = obj.GetComponent<EnemyProjectile>();
                    proj.bulletPool = sharedBulletPool;
                    return proj;
                },
                actionOnGet: null, 
                actionOnRelease: (proj) => proj.gameObject.SetActive(false),
                actionOnDestroy: DestroyImmediate,
                collectionCheck: true,
                defaultCapacity: 50,
                maxSize: 200
            );
        }
    }

    protected virtual void Update()
    {
        stateMachine.Start();
    }

    public bool CanSeeTarget() => DistanceToTarget() < 10f;
    public float DistanceToTarget() => target ? Vector3.Distance(transform.position, target.position) : Mathf.Infinity;

    public void Shoot()
    {
        if (bulletPrefab && firePoint && firePoint2 && Time.time >= nextFireTime)
        {
            EnemyProjectile p1 = sharedBulletPool.Get();
            p1.bulletPool = sharedBulletPool;
            p1.Launch(firePoint.position, firePoint.rotation, -firePoint.up * projectileSpeed, projectileLifetime);

            EnemyProjectile p2 = sharedBulletPool.Get();
            p2.bulletPool = sharedBulletPool;
            p2.Launch(firePoint2.position, firePoint2.rotation, -firePoint2.up * projectileSpeed, projectileLifetime);

            nextFireTime = Time.time + 1f / fireRate;
        }
    }

    public void FaceTarget()
    {
        if (!target) return;
        Vector3 direction = target.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle + 90f);
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    public virtual void Dies()
    {
        audioManager =referenceManager.AudioManager;
        audioManager.PlayExplode(audioManager.explodeSource.clip);
        if (hasBeenReleased)
            return;

        hasBeenReleased = true;

        spawner?.NotifyEnemyCleared();

        if (scoreManager != null)
        {
            scoreManager.AddScore(10);
        }

        if (spriteExplosionPrefab)
        {
            Instantiate(spriteExplosionPrefab, transform.position, transform.rotation);
        }

        if (enemyPool != null)
        {
            enemyPool.Release(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}

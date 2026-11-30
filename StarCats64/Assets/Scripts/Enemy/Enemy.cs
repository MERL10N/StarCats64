using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

public class Enemy : MonoBehaviour
{
    public StateMachine stateMachine { get; private set; }
    public SpriteRenderer spriteRenderer { get; private set; }

    public Transform target;

    public float moveSpeed = 0.2f;
    public float angleOfRotation = 30f;

    public HealthManager healthManager { get; private set; }

    public IObjectPool<GameObject> enemyPool;
    private ReferenceManager referenceManager;
    private ScoreManager scoreManager;
    private EnemySpawner spawner;
    private bool hasBeenReleased;
    private Rigidbody2D rb2d;

    [Header("Shooting")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private Transform firePoint2;
    [SerializeField] private float fireRate = 1f;
    [SerializeField] private float nextFireTime = 0f;
    [SerializeField] private float projectileSpeed = 15f;
    [SerializeField] private float projectileLifetime = 2f;

    private ObjectPool<GameObject> bulletPool;

    [SerializeField]
    private GameObject spriteExplosionPrefab;

    public void SetPool(ObjectPool<GameObject> pool)
    {
        enemyPool = pool;
    }

    public void SetSpawner(EnemySpawner enemySpawner)
    {
        spawner = enemySpawner;
    }

    private void Awake()
    {
        rb2d = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        healthManager = GetComponent<HealthManager>();
        stateMachine = GetComponent<StateMachine>() ?? gameObject.AddComponent<StateMachine>();
    }

    private void OnEnable()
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
        stateMachine.ChangeState(new ChaseState(this));
    }

    private void Start()
    {
        referenceManager = ReferenceManager.Instance;
        if (referenceManager != null)
        {
            scoreManager = referenceManager.ScoreManager;
        }

        bulletPool = new ObjectPool<GameObject>(
            createFunc: () =>
            {
                GameObject obj = Instantiate(bulletPrefab);
                EnemyProjectile proj = obj.GetComponent<EnemyProjectile>();
                if (proj)
                {
                    proj.bulletPool = bulletPool;
                }
                return obj;
            },
            actionOnGet: (obj) => obj.SetActive(true),
            actionOnRelease: (obj) => obj.SetActive(false),
            actionOnDestroy: Destroy,
            collectionCheck: false,
            defaultCapacity: 20,
            maxSize: 100
        );
    }

    private void Update()
    {
        stateMachine.Start();
    }

    public bool CanSeeTarget() => DistanceToTarget() < 10f;
    public float DistanceToTarget() => target ? Vector3.Distance(transform.position, target.position) : Mathf.Infinity;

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
        if (projectile.activeSelf && bulletPool != null)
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

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    public void Dies()
    {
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

using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class Enemy : MonoBehaviour
{
    public StateMachine stateMachine { get; private set; }
    public SpriteRenderer spriteRenderer { get; private set; }
    
    public Transform target;

    public float moveSpeed = 0.2f;
    public float angleOfRotation = 30f;
    
    private HealthManager healthManager;
        
    [Header("Shooting")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private Transform firePoint2;
    [SerializeField] private float fireRate = 1;
    [SerializeField] private float nextFireTime = 0f;
    [SerializeField] private float projectileSpeed = 15f;
    [SerializeField] private float projectileLifetime = 2f;

    private UnityEngine.Pool.ObjectPool<GameObject> bulletPool;

    
    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        stateMachine = gameObject.AddComponent<StateMachine>();
        stateMachine.ChangeState(new IdleState(this));
        healthManager = GetComponent<HealthManager>();
        
        bulletPool = new UnityEngine.Pool.ObjectPool<GameObject>(
            createFunc: () =>
            {
                GameObject obj = Instantiate(bulletPrefab);
                PlayerProjectile proj = obj.GetComponent<PlayerProjectile>();
                if (proj)
                {
                    proj.BulletPool = bulletPool;
                }

                return obj;
            },
            actionOnGet: (obj) =>
            {
                obj.transform.position = firePoint.position;
                obj.transform.rotation = firePoint.rotation;
                obj.SetActive(true);
            },
            actionOnRelease: (obj) => obj.SetActive(false),
            actionOnDestroy: (obj) => Destroy(obj),
            collectionCheck: false,
            defaultCapacity: 20,
            maxSize: 100
        );
    }

    private void Update()
    {
        stateMachine.Update();
        Debug.Log("Enemy Health: " + healthManager.health);
        if (healthManager.health == 0)
        {
            Dies();
        }
    }

    public bool CanSeeTarget() => DistanceToTarget() < 10f;
    public float DistanceToTarget() => target ? Vector3.Distance(transform.position, target.position) : Mathf.Infinity;

    public void Shoot()
    {
        if (bulletPrefab && firePoint && firePoint2)
        {
            if (Time.time >= nextFireTime)
            {
                GameObject projectile = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
                GameObject projectile2 = Instantiate(bulletPrefab, firePoint2.position, firePoint2.rotation);
                
                Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();
                Rigidbody2D rb2 = projectile2.GetComponent<Rigidbody2D>();

                if (rb && rb2)
                {
                    rb.linearVelocity = -firePoint.up * projectileSpeed;
                    rb2.linearVelocity = -firePoint.up * projectileSpeed;
                }

                nextFireTime = Time.time + 1f / fireRate;
       
                bulletPrefab.transform.position = Vector3.MoveTowards(bulletPrefab.transform.position, target.position, projectileSpeed * Time.deltaTime);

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

    public void Dies()
    {
        Destroy(gameObject);
    }
}
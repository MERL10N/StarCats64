using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Pool;

public class RocketLauncher : Weapon
{
    [SerializeField]
    private GameObject rocketPrefab;

    [SerializeField] 
    private GameObject spriteExplosionPrefab;
    
    [SerializeField]
    private Transform firePoint;
    
    [SerializeField]
    private float projectileSpeed = 5f;

    [SerializeField] 
    private float projectileLifetime = 2f;
   
    [SerializeField]
    private InputAction fireRocket;

    private ObjectPool<GameObject> bulletPool;
    
    
    void Start()
    {
        fireRocket = InputSystem.actions.FindAction("FireRocket");
        bulletPool = new ObjectPool<GameObject>(
            createFunc: () => 
            {
                GameObject obj = Instantiate(rocketPrefab);
                if (obj.TryGetComponent(out RocketProjectile proj))
                {
                    proj.rocketPool = bulletPool;
                    proj.explosionPrefab = spriteExplosionPrefab;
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
            actionOnDestroy: DestroyImmediate,
            collectionCheck: false,
            defaultCapacity: 20,
            maxSize: 100
        );
    }

    // Update is called once per frame
    void Update()
    {
        if (fireRocket.IsPressed())
        {
            Fire();
        }
    }

    protected override void FireWeapon()
    {
        GameObject projectile = bulletPool.Get();
        Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = firePoint.up * projectileSpeed;
        }
        
        StartCoroutine(ExplodeRoutine(projectile, projectileLifetime));
    }
    
    
    private IEnumerator ExplodeRoutine(GameObject rocket, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (rocket == null || !rocket.activeSelf) 
            yield break;
        if (rocket.TryGetComponent(out RocketProjectile proj))
        {
            proj.Explode();
        }
        else
        {
            bulletPool.Release(rocket);
        }
    }
}


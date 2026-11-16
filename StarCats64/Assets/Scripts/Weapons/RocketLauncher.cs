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
            createFunc: () => Instantiate(rocketPrefab),
            actionOnGet: (obj) =>
            {
                obj.transform.position = firePoint.position;
                obj.transform.rotation = firePoint.rotation;
                obj.SetActive(true);
            },
            actionOnRelease: (obj) => obj.SetActive(false),
            actionOnDestroy: (obj) => obj.SetActive(obj),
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
        Debug.Log("Pew!");
        
        StartCoroutine(ExplodeRoutine(projectile, projectileLifetime));
    }

    protected override void DoDamage(int damage)
    {
    }
    
    private IEnumerator ExplodeRoutine(GameObject rocket, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (!rocket) yield break;
        if (spriteExplosionPrefab)
        {
            Instantiate(spriteExplosionPrefab, rocket.transform.position, rocket.transform.rotation);
        }
        if (rocket.activeSelf)
        {
            rocket.SetActive(false);
        }
    }
}


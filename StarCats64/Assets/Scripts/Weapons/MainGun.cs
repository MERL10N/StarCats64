using System.Collections;
using System.Reflection.Metadata.Ecma335;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Pool;

public class MainGun : Weapon
{
    [SerializeField]
    private GameObject bulletPrefab;
    
    [SerializeField] 
    private Transform firePoint;
    
   [SerializeField]
   private float projectileSpeed = 15f;

   [SerializeField] 
   private float projectileLifetime = 2f;
   
   [SerializeField]
   private InputAction fireMachineGun;
   
   private ObjectPool<GameObject> bulletPool;

   private void Start()
   {
       fireMachineGun = InputSystem.actions.FindAction("Attack");
       bulletPool = new ObjectPool<GameObject>(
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

    // Update is called once per frame
    private void Update()
    {
        if (fireMachineGun.IsPressed())
        {
            Fire();
        }
    }

    // ReSharper disable Unity.PerformanceAnalysis
    protected override void FireWeapon()
    {
        GameObject projectile = bulletPool.Get();
        Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();
        if (rb)
        {
            rb.linearVelocity = firePoint.up * projectileSpeed;
        }
        
        StartCoroutine(ReleaseAfterTime(projectile, projectileLifetime));
    }
    

    private IEnumerator ReleaseAfterTime(GameObject projectile, float time)
    {
        yield return new WaitForSeconds(time);
        if (projectile.activeSelf)
        {
            bulletPool.Release(projectile);
        }
    }
}

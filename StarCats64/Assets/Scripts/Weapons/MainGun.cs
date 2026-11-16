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

   void Start()
   {
       fireMachineGun = InputSystem.actions.FindAction("Attack");
       bulletPool = new ObjectPool<GameObject>(
           createFunc: () => Instantiate(bulletPrefab),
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
        if (fireMachineGun.IsPressed())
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
        
        ReleaseAfterTime(projectile, projectileLifetime);
    }

    protected override void DoDamage(int health)
    {
        
    }

    private IEnumerator ReleaseAfterTime(GameObject projectile, float time)
    {
        yield return new WaitForSeconds(time);
        if (projectile.activeSelf)
        {
            projectile.SetActive(false);
        }
    }
}

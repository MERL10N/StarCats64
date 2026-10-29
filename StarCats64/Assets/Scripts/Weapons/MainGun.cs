using System.Reflection.Metadata.Ecma335;
using UnityEngine;
using UnityEngine.InputSystem;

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

   void Start()
   {
       fireMachineGun = InputSystem.actions.FindAction("Attack");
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
        GameObject projectile = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = firePoint.up * projectileSpeed;
        }
        Debug.Log("Pew!");
        
        Destroy(projectile, projectileLifetime);
    }

    override protected void ExecuteFire()
    {
        return;
    }
}

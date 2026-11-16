using UnityEngine;
using UnityEngine.InputSystem;

public abstract class Weapon : MonoBehaviour
{
    public string weaponName;
    public float fireRate = 5f;
    public bool hasInfiniteAmmo;
    public int currentAmmo = 0;
   
    
    private float nextFireTime = 0f;

    protected void Fire()
    {
        if (Time.time >= nextFireTime)
        {
            if (hasInfiniteAmmo || currentAmmo > 0)
            {
                nextFireTime = Time.time + 1f / fireRate;
                if (!hasInfiniteAmmo) 
                    currentAmmo--;

                FireWeapon();
            }
            else
            {
                Debug.Log("Out of ammo!");
            }
        }
    }
    protected abstract void FireWeapon();

    protected abstract void DoDamage(int health);
}



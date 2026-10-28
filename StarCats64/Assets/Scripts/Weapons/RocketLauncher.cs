using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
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

    void Start()
    {
        fireRocket = InputSystem.actions.FindAction("FireRocket");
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
        GameObject projectile = Instantiate(rocketPrefab, firePoint.position, firePoint.rotation);
        Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = firePoint.up * projectileSpeed;
        }
        Debug.Log("Pew!");
        
        StartCoroutine(ExplodeRoutine(projectile, projectileLifetime));
    }
    
    private IEnumerator ExplodeRoutine(GameObject rocket, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (!rocket) yield break;
        if (spriteExplosionPrefab)
        {
            Instantiate(spriteExplosionPrefab, rocket.transform.position, rocket.transform.rotation);
        }
        Destroy(rocket);
    }
}


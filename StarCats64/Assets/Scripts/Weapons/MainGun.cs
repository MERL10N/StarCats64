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

    [SerializeField] private InputActionReference shootActionReference;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        if (shootActionReference.action.triggered)
        {
            FireWeapon();
        }
    }

    private void FireWeapon()
    {
       // coolDownTimer = fireDelay;
        Debug.Log("Pew!");
        Instantiate(bulletPrefab, transform.position, transform.rotation);
    }

    override protected void ExecuteFire()
    {
        return;
    }
}

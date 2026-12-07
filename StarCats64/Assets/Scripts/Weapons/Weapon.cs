using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Pool;

public abstract class Weapon : MonoBehaviour
{
    public string weaponName;
    public float fireRate = 5f;
    public bool hasInfiniteAmmo;
    public int currentAmmo = 0;
    
    
    private float nextFireTime = 0f;

    private ReferenceManager referenceManager;
    private UnityEvent PauseEvent;
    private UnityEvent ResumeEvent;

    void Start()
    {
        referenceManager = ReferenceManager.Instance;
        
        PauseEvent = referenceManager.PauseManager.pausedEvent;
        ResumeEvent = referenceManager.PauseManager.resumedEvent;
        PauseEvent.AddListener(onPauseTrigger);
        ResumeEvent.AddListener(onResumeTrigger);
    }

    // ReSharper disable Unity.PerformanceAnalysis
    protected void Fire()
    {
        referenceManager = ReferenceManager.Instance;

        if (!(Time.time >= nextFireTime))
            return;
        
        if (hasInfiniteAmmo || currentAmmo > 0)
        {
            nextFireTime = Time.time + 1f / fireRate;
            if (!hasInfiniteAmmo) 
                currentAmmo--;

            FireWeapon();
        }

        if (referenceManager && referenceManager.AudioManager.sfxSource)
        {
            referenceManager.AudioManager.PlaySFX(referenceManager.AudioManager.sfxSource.clip);
        }
    }
    protected abstract void FireWeapon();

    protected void onPauseTrigger()
    {
        gameObject.SetActive(false);
    }

    protected void onResumeTrigger()
    {
        gameObject.SetActive(true);
    }
}



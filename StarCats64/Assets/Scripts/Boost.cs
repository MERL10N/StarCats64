using UnityEngine;
using UnityEngine.Events;

public abstract class Boost : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioClip powerUpSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()
    {
        
    }
    public abstract void Trigger();

    private void OnTriggerEnter2D(Collider2D other)
    {

        if (other.CompareTag("BoostDespawn"))
        {
            Destroy(gameObject);
            return;
        }

        if (!other.CompareTag("Player"))
            return;

        Trigger();
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(powerUpSound);
        }
        Destroy(gameObject);
    }

}

using UnityEngine;

public abstract class Boost : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
  
    }
    public abstract void Trigger();

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        Trigger();
        Destroy(gameObject);
    }
}

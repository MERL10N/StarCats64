using UnityEngine;

public class Boost : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    
    }
    public virtual void Trigger()
    {

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Trigger();
        Destroy(gameObject);
    }
}

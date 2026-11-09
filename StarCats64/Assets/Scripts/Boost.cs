using UnityEngine;
using UnityEngine.Events;

public abstract class Boost : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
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
        Destroy(gameObject);
    }

    protected void onPauseTrigger()
    {
        this.gameObject.SetActive(false);
        Debug.Log("meow");
    }

    protected void onResumeTrigger()
    {
        this.gameObject.SetActive(true);
    }
}

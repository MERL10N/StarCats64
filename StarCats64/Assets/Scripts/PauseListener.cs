using UnityEngine;
using UnityEngine.Events;

public class PauseListener : MonoBehaviour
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

    // Update is called once per frame

    private void onPauseTrigger()
    {
        gameObject.SetActive(false);
    }

    private void onResumeTrigger()
    {
        gameObject.SetActive(true);

    }
}

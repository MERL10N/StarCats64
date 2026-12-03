using Ink.Runtime;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class DialogueManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private ReferenceManager referenceManager;

    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private GameObject dialogueBox;

    InputAction next;

    //Runtime Vars
    public bool isTypeWriterRunning = false;
    public bool IsDialogueRunning = false;
    private string currentTypeStr;
  

    //Tuning Vars
    [SerializeField] private float typeWriterSpeed;

    // Ink setup
    private Story story;
    public TextAsset dialogueTextAsset;
    public TextAsset[] dialogueAssetList;
    private UnityEvent PauseEvent;
    private UnityEvent ResumeEvent;
    private float timer;

    void Start()
    {
        referenceManager = ReferenceManager.Instance;
        PauseEvent = referenceManager.PauseManager.pausedEvent;
        ResumeEvent = referenceManager.PauseManager.resumedEvent;

        PauseEvent.AddListener(onPauseTrigger);
        ResumeEvent.AddListener(onResumeTrigger);

        StartNextStory();
        timer = 5f;
        
    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            StepDialogue();
            timer = 5f;
        }
    }

    public void startDialogue(TextAsset inkjson)
    {
        story = new Story(inkjson.text);
        StepDialogue();
        dialogueBox.SetActive(true);
    }

    private void StepDialogue()
    {
        if (isTypeWriterRunning)
        {
            StopAllCoroutines();
            dialogueText.text = currentTypeStr;
            isTypeWriterRunning = false;
        } else if (gameObject != null && story.canContinue)
        {
            currentTypeStr = story.Continue();
            StartCoroutine(TypeWriter(currentTypeStr));
        }
        else
        {
            dialogueText.text = "";
            dialogueBox.SetActive(false);
        }

    }

    private IEnumerator TypeWriter(string dialogue)
    {
        isTypeWriterRunning = true;
        string stringToBuild = "";
        currentTypeStr = dialogue;

        foreach (char character in dialogue)
        {
            stringToBuild = stringToBuild + character;
            dialogueText.text = stringToBuild;
            yield return new WaitForSeconds(typeWriterSpeed);
        }
        isTypeWriterRunning = false;
    }

    private void onPauseTrigger()
    {
        dialogueBox.SetActive(false);
    }

    private void onResumeTrigger() 
    {
        dialogueBox.SetActive(true);
    }

    public void StartNextStory()
    {
        int level;
        if (referenceManager != null) level = referenceManager.LevelManager.CurrentLevel;
        else level = 1;

        if (dialogueAssetList.Length >= level) startDialogue(dialogueAssetList[level - 1]);
    }
}

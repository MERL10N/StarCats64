using UnityEngine;

public class ReferenceManager : MonoBehaviour
{
    public static ReferenceManager Instance { get; private set; }
    public DialogueManager DialogueManager;
    public PauseManager PauseManager;
    public BoostManager BoostManager;
    public ScoreManager ScoreManager;
    public HealthManager HealthManager;
    public EnemySpawner EnemySpawner;
    public LevelManager LevelManager;
    public AudioManager AudioManager;
    public Weapon playerRocket;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        // enforce singleton
        if (Instance != null)
        {
            Debug.LogError("More than one reference manager");
        }

        Instance = this;   
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

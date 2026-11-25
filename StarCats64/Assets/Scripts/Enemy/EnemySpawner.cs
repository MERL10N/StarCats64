using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemy;
    [SerializeField] private float minimumSpawnTime;
    [SerializeField] private float maximumSpawnTime;
    private float timeUntilNextSpawn;

    private Camera mainCamera;
    
    
    void Start()
    {
        mainCamera = Camera.main;
        SetTimeUntilNextSpawn();
    }

    // Update is called once per frame
    void Update()
    {
        timeUntilNextSpawn -= Time.deltaTime;
        if (timeUntilNextSpawn <= 0)
        {
            SpawnEnemy();
            SetTimeUntilNextSpawn();
        }
    }
    private void SetTimeUntilNextSpawn()
    {
        timeUntilNextSpawn = Random.Range(minimumSpawnTime, maximumSpawnTime);
    }

    private void SpawnEnemy()
    {
        Vector3 minScreenBounds = mainCamera.ScreenToWorldPoint(new Vector3(0, 1, 0));
        Vector3 maxScreenBounds = mainCamera.ScreenToWorldPoint(new Vector3(Screen.width, 1, 0));
        
        float randomX = Random.Range(minScreenBounds.x, maxScreenBounds.x);
        float topY = transform.position.y;
        
        Instantiate(enemy, new Vector3(randomX, topY, 0), Quaternion.identity).SetActive(true);
    }
}

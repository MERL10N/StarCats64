using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private float minimumSpawnTime;
    [SerializeField] private float maximumSpawnTime;
    [SerializeField] private float timeBetweenWaves = 3.0f;
    
    
    [Header("Wave")]
    [SerializeField] private int currentWave = 1;
    [SerializeField] private int waveEnemyMultiplier = 10;
    [SerializeField] private int waveEnemyTotalCount;
    [SerializeField] private int enemiesRemaining;
    [SerializeField] private bool isWaveActive;
    
    private float timeUntilNextSpawn;
    private Camera mainCamera;
    private ObjectPool<GameObject> enemyPool;
    
    void Start()
    {
        mainCamera = Camera.main;
        enemyPool = new ObjectPool<GameObject>(
            createFunc: () =>
            {
                GameObject newEnemy = Instantiate(enemyPrefab);
                if (newEnemy.TryGetComponent(out Enemy enemy))
                {
                    enemy.SetPool(enemyPool);
                    enemy.SetSpawner(this);
                }
                return newEnemy;
            },
            actionOnGet: (newEnemy) =>
            {
                newEnemy.SetActive(true);
            },
            actionOnRelease: (newEnemy) => newEnemy.SetActive(false),
            actionOnDestroy: Destroy,
            collectionCheck: false,
            defaultCapacity: 10,
            maxSize: 50

        );
  
        StartNextWave();
    }

    // Update is called once per frame
    void Update()
    {
        timeUntilNextSpawn -= Time.deltaTime;
        if (timeUntilNextSpawn <= 0)
        {
            SetTimeUntilNextSpawn();
        }
    }
    private void SetTimeUntilNextSpawn()
    {
        timeUntilNextSpawn = Random.Range(minimumSpawnTime, maximumSpawnTime);
    }

    private void StartNextWave()
    {
        waveEnemyTotalCount = CalculateEnemyWaveCount();
        enemiesRemaining = waveEnemyTotalCount;
        StartCoroutine(SpawnWave());
    }
    private int CalculateEnemyWaveCount()
    {
        return currentWave + waveEnemyMultiplier;
    }

    private IEnumerator SpawnWave()
    {
        isWaveActive = true;
        int spawnedEnemies = 0;
        while (spawnedEnemies < waveEnemyTotalCount)
        {
            SetTimeUntilNextSpawn();
            yield return new WaitForSeconds(timeUntilNextSpawn);
            SpawnEnemy();
            spawnedEnemies++;
        }
        isWaveActive = false;
    }

    public void NotifyEnemyCleared()
    {
        enemiesRemaining = Mathf.Max(0, enemiesRemaining - 1);

        if (!isWaveActive && enemiesRemaining == 0)
        {
            StartCoroutine(AdvanceWaveAfterDelay());
        }
    }

    private IEnumerator AdvanceWaveAfterDelay()
    {
        yield return new WaitForSeconds(timeBetweenWaves);
        currentWave++;
        StartNextWave();
    }
    private void SpawnEnemy()
    {
        Vector3 minScreenBounds = mainCamera.ScreenToWorldPoint(new Vector3(0, 1, 0));
        Vector3 maxScreenBounds = mainCamera.ScreenToWorldPoint(new Vector3(Screen.width, 1, 0));
        
        float randomX = Random.Range(minScreenBounds.x, maxScreenBounds.x);
        float topY = transform.position.y;


        GameObject spawnedEnemy = enemyPool.Get();
        spawnedEnemy.transform.SetPositionAndRotation(new Vector3(randomX, topY, 0), Quaternion.identity);
    }

}

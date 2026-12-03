using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class EnemySpawner : MonoBehaviour
{
    public enum EnemyType { ShibaBrown, ShibaYellow, ShibaWhite }

    private ReferenceManager referenceManager;
    private LevelManager levelManager;

    [System.Serializable]
    public struct EnemyConfig
    {
        public EnemyType enemyType;
        public GameObject enemyPrefab;
        public int initialPoolSize;
    }

    [SerializeField] private EnemyConfig[] enemyConfigs;
    [SerializeField] private GameObject enemyBossPrefab;
    [SerializeField] private float minimumSpawnTime = 1f;
    [SerializeField] private float maximumSpawnTime = 2f;
    [SerializeField] private float timeBetweenWaves = 3.0f;

    [Header("Wave")]
    [SerializeField] private int currentWave = 1;
    [SerializeField] private int waveEnemyMultiplier = 10;
    [SerializeField] private int waveEnemyTotalCount;
    [SerializeField] private int enemiesRemaining;
    [SerializeField] private bool isWaveActive;

    private Camera mainCamera;
    private Dictionary<EnemyType, ObjectPool<GameObject>> enemyPools;
    private List<EnemyType> availableTypes;

    void Start()
    {
        mainCamera = Camera.main;
        InitializeEnemyPools();
        StartNextWave();

        referenceManager = ReferenceManager.Instance;
        levelManager = referenceManager.LevelManager;
    }

    private void InitializeEnemyPools()
    {
        enemyPools = new Dictionary<EnemyType, ObjectPool<GameObject>>();

        foreach (EnemyConfig config in enemyConfigs)
        {
            if (config.enemyPrefab == null)
            {
                Debug.LogWarning($"Missing prefab for {config.enemyType} in EnemySpawner!");
                continue;
            }

            if (enemyPools.ContainsKey(config.enemyType))
            {
                Debug.LogWarning($"Duplicate EnemyType {config.enemyType} in EnemySpawner Inspector! Skipping duplicate.");
                continue;
            }

            EnemyConfig currentConfig = config;
            ObjectPool<GameObject> enemyPool = null;

            enemyPool = new ObjectPool<GameObject>(
                createFunc: () =>
                {
                    GameObject newEnemy = Instantiate(currentConfig.enemyPrefab);
                    Enemy enemy = newEnemy.GetComponentInChildren<Enemy>(true);
                    if (enemy != null)
                    {
                        enemy.SetPool(enemyPool);
                        enemy.SetSpawner(this);
                    }
                    else
                    {
                        Debug.LogError($"Prefab {currentConfig.enemyPrefab.name} is missing the Enemy component!");
                    }

                    return newEnemy;
                },
                actionOnGet: (newEnemy) => { },
                actionOnRelease: (newEnemy) => newEnemy.SetActive(false),
                actionOnDestroy: Destroy,
                collectionCheck: false,
                defaultCapacity: currentConfig.initialPoolSize,
                maxSize: 50
            );

            enemyPools.Add(currentConfig.enemyType, enemyPool);
        }

        availableTypes = new List<EnemyType>(enemyPools.Keys);
        Debug.Log($"Initialized {availableTypes.Count} enemy pools: {string.Join(", ", availableTypes)}");
    }

    public void ClearAllEnemies()
    {
        foreach (ObjectPool<GameObject> enemyPool in enemyPools.Values)
        {
            enemyPool.Dispose();
        }

        currentWave = 1;
    }

    private void StartNextWave()
    {
        waveEnemyTotalCount = currentWave + waveEnemyMultiplier;
        enemiesRemaining = waveEnemyTotalCount;
        StartCoroutine(SpawnWave());
    }

    private IEnumerator SpawnWave()
    {
        isWaveActive = true;
        int spawnedEnemies = 0;

        while (spawnedEnemies < waveEnemyTotalCount)
        {
            float waitTime = Random.Range(minimumSpawnTime, maximumSpawnTime);
            yield return new WaitForSeconds(waitTime);
            SpawnEnemy();
            spawnedEnemies++;
        }

        isWaveActive = false;
    }

    public void SpawnBoss()
    {
        mainCamera = Camera.main;

        Vector3 minScreenBounds = mainCamera.ScreenToWorldPoint(new Vector3(0, 1, 0));
        Vector3 maxScreenBounds = mainCamera.ScreenToWorldPoint(new Vector3(Screen.width, 1, 0));

        float randomX = Random.Range(minScreenBounds.x, maxScreenBounds.x);
        float topY = transform.position.y;

        GameObject spawnedEnemy = Instantiate(enemyBossPrefab);
        spawnedEnemy.transform.SetPositionAndRotation(new Vector3(randomX, topY, 0), Quaternion.identity);
        spawnedEnemy.SetActive(true);
    }

    public void NotifyEnemyCleared()
    {
        enemiesRemaining = Mathf.Max(0, enemiesRemaining - 1);
        levelManager.EnemyDefeated();

        //if (!isWaveActive && enemiesRemaining == 0)
        //{
        //    StartCoroutine(AdvanceWaveAfterDelay());
        //}
    }

    private IEnumerator AdvanceWaveAfterDelay()
    {
        yield return new WaitForSeconds(timeBetweenWaves);
        currentWave++;
        StartNextWave();
    }

    private void SpawnEnemy()
    {
        if (availableTypes == null || availableTypes.Count == 0)
            return;

        EnemyType chosenType = availableTypes[Random.Range(0, availableTypes.Count)];

        Vector3 minScreenBounds = mainCamera.ScreenToWorldPoint(new Vector3(0, 1, 0));
        Vector3 maxScreenBounds = mainCamera.ScreenToWorldPoint(new Vector3(Screen.width, 1, 0));

        float randomX = Random.Range(minScreenBounds.x, maxScreenBounds.x);
        float topY = transform.position.y;

        GameObject spawnedEnemy = enemyPools[chosenType].Get();
        spawnedEnemy.transform.SetPositionAndRotation(new Vector3(randomX, topY, 0), Quaternion.identity);
        spawnedEnemy.SetActive(true);
    }

    public int GetCurrentWave()
    {
        return currentWave;
    }

    public bool GetWaveActive()
    {
        return isWaveActive;
    }
}

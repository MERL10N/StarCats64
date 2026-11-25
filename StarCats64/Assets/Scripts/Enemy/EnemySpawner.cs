using UnityEngine;
using UnityEngine.Pool;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private float minimumSpawnTime;
    [SerializeField] private float maximumSpawnTime;
    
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
                Enemy enemy = newEnemy.GetComponent<Enemy>();
                if (enemy)
                {
                    enemy.EnemyPool = enemyPool;
                }

                return newEnemy;
            },
            actionOnGet: (newEnemy) =>
            {
                newEnemy.SetActive(true);
            },
            actionOnRelease: (newEnemy) => newEnemy.SetActive(false),
            actionOnDestroy: (newEnemy) => Destroy(newEnemy),
            collectionCheck: true,
            defaultCapacity: 10,
            maxSize: 50

        );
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


        GameObject spawnedEnemy = enemyPool.Get();
        spawnedEnemy.transform.SetPositionAndRotation(new Vector3(randomX, topY, 0), Quaternion.identity);
    }
}

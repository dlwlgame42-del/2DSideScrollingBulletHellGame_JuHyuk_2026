using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject[] arrayEnemyPrefabs;
    [SerializeField]
    private int enemySpawnCount = 30;
    [SerializeField]
    private Transform[] enemySpawnPoints;
    [SerializeField]
    private float enemySpawnTime = 2f;

    private int currentEnemyCount = 0;
    private float currentSpawnTime = 0;

    private void Update()
    {
        if ( currentEnemyCount+1 >  enemySpawnCount)
        {
            return;
        }

        currentSpawnTime += Time.deltaTime;

        if (currentSpawnTime >= enemySpawnTime)
        {
            int enemyIndex = Random.Range(0, arrayEnemyPrefabs.Length);
            int spawnPointIndex = Random.Range(0, enemySpawnPoints.Length);

            GameObject clone = Instantiate(arrayEnemyPrefabs[enemyIndex], enemySpawnPoints[spawnPointIndex].position, Quaternion.identity);

            currentEnemyCount++;
            currentSpawnTime = 0.0f;
        }
    }
}

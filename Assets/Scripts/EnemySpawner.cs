using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public class EnemySpawnData
{
    public GameObject prefab;
    public int weight;
}

public class EnemySpawner : MonoBehaviour
{

    [SerializeField]
    private EnemySpawnData[] enemySpawnDatas;
    [SerializeField]
    private GameObject bossPrefab;
    [SerializeField]
    private GameObject bossHPPrefab;
    [SerializeField]
    private int enemySpawnCount = 30;
    [SerializeField]
    private Transform[] enemySpawnPoints;
    [SerializeField]
    private float enemySpawnTime = 2f;
    [SerializeField]
    private GameObject enemyHPSliderPrefab;
    [SerializeField]
    private Transform canvasTransform;

    [SerializeField]
    private PlayerController playerController;

    private int currentEnemyCount = 0;
    private float currentSpawnTime = 0;

    private void Update()
    {
        currentSpawnTime += Time.deltaTime;

        if (currentEnemyCount + 1 == enemySpawnCount)
        {
            if (currentSpawnTime < 5f)
            {
                return;
            }
            GameObject boss = Instantiate(bossPrefab, enemySpawnPoints[2].position, Quaternion.identity);
            boss.GetComponent<EnemyBase>().SetUp(playerController);

            SpawnBossHPSlider(boss);
            currentEnemyCount++;
            return;
        }

        if (currentEnemyCount + 1 > enemySpawnCount)
        {
            return;
        }


        if (currentSpawnTime >= enemySpawnTime)
        {
            int spawnPointIndex = Random.Range(0, enemySpawnPoints.Length);

            GameObject clone = Instantiate(RandomEnemy(), enemySpawnPoints[spawnPointIndex].position, Quaternion.identity);
            clone.GetComponent<EnemyBase>().SetUp(playerController);

            SpawnEnemyHPSlider(clone);

            currentEnemyCount++;
            currentSpawnTime = 0.0f;
        }
    }

    private GameObject RandomEnemy()
    {
        int totalWeight = 0;
        foreach(var enemydata in enemySpawnDatas) 
        {
            totalWeight += enemydata.weight;
        }

        int randomWeight = Random.Range(0, totalWeight);
        int current = 0;

        foreach(var enemydata in enemySpawnDatas)
        {
            current += enemydata.weight;
            if(current > randomWeight)
            {
                return enemydata.prefab;
            }
        }
        Debug.LogError("Enemy Spawn Error");
        return null;
    }

    private void SpawnEnemyHPSlider(GameObject clone)
    {
        GameObject slider = Instantiate(enemyHPSliderPrefab);
        slider.transform.SetParent(canvasTransform);
        slider.transform.localScale = Vector3.one;

        slider.GetComponent<HPSliderSetter>().Setup(clone.transform);
        slider.GetComponent<EnemyHPViewer>().Setup(clone.GetComponent<EnemyHP>());
    }

    private void SpawnBossHPSlider(GameObject boss)
    {
        GameObject slider = Instantiate(bossHPPrefab, canvasTransform, false);

        slider.GetComponent<EnemyHPViewer>().Setup(boss.GetComponent<EnemyHP>());

    }

}

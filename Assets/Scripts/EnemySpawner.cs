using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public class EnemySpawnData
{
    [Header("EnemySpawn")]
    public GameObject prefab;
    public int itemDropWeight;
    public int weight;

    [Header("DropItem")]
    public ItemData[] itemData;
}

public class EnemySpawner : MonoBehaviour
{
    private StageData stageData;

    private EnemySpawnData[] enemySpawnDatas;
    private GameObject bossPrefab;
    [SerializeField]
    private GameObject bossHPPrefab;

    [SerializeField]
    private Transform[] enemySpawnPoints;

    private int enemySpawnCount;
    private float enemySpawnTime;

    [SerializeField]
    private GameObject enemyHPSliderPrefab;
    [SerializeField]
    private Transform canvasTransform;
    [SerializeField]
    private GameObject warningText;

    [SerializeField]
    private PlayerController playerController;

    private int currentEnemyCount = 0;
    private float currentSpawnTime = 0;

    private void Awake()
    {
        stageData = StageManager.Instance.CurrentStageData;
        enemySpawnDatas = stageData.EnemySpawnDatas;
        enemySpawnCount = stageData.EnemyCount;
        enemySpawnTime = stageData.EnemySpawnTime;
        bossPrefab = stageData.BossPrefab;
    }

    private void Update()
    {
        currentSpawnTime += Time.deltaTime;

        if (currentEnemyCount == enemySpawnCount)
        {
            if (currentSpawnTime < 7f)
            {
                return;
            }
            StartCoroutine(SpawnBoss());
            currentEnemyCount++;
            return;
        }

        if (currentEnemyCount > enemySpawnCount)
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

    private IEnumerator SpawnBoss()
    {
        warningText.SetActive(true);

        GameObject boss = Instantiate(bossPrefab, enemySpawnPoints[2].position, Quaternion.identity);
        boss.GetComponent<EnemyBase>().SetUp(playerController);

        SpawnBossHPSlider(boss);

        yield return new WaitForSeconds(3f);

        warningText.SetActive(false);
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

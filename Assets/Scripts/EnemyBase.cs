using Unity.IO.LowLevel.Unsafe;
using UnityEngine;
[System.Serializable]
public class ItemData
{
    public GameObject prefab;
    public int weight;
}

public class EnemyBase : MonoBehaviour
{
    protected StageData stageData;
    [SerializeField]
    protected int scorePoint = 100;
    [SerializeField]
    protected float itemWeight = 5;

    [SerializeField]
    protected int enemyNUM = 0;

    protected ItemData[] itemDatas;

    [SerializeField]
    protected GameObject explosionPrefab;

    protected PlayerController playerController;
    protected Movement2D movement;

    protected float damage = 1;

    protected virtual void Awake()
    {
        stageData = StageManager.Instance.CurrentStageData;
        movement = GetComponent<Movement2D>();
        itemDatas = stageData.EnemySpawnDatas[enemyNUM].itemData;
    }

    public void SetUp(PlayerController playerController)
    {
        this.playerController = playerController;
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerHP>().TakeDamage(damage);
            OnDie();
        }
    }

    public virtual void OnDie()
    {
        playerController.Score += scorePoint;
        int rand = Random.Range(0, 100);
        if (rand < itemWeight)
        {
            Instantiate(RandomItem(), transform.position, Quaternion.identity);
        }

        Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    private GameObject RandomItem()
    {
        int totalWeight = 0;
        foreach (var item in itemDatas)
        {
            totalWeight += item.weight;
        }
        int randItem = Random.Range(0, totalWeight);
        int current = 0;

        foreach (var item in itemDatas) 
        {
            current += item.weight;
            if(current > randItem)
            {
                return item.prefab;
            } 
        }
        Debug.LogError("Item Spawn Error");
        return null;
    }
}

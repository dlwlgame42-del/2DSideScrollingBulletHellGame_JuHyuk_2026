using UnityEngine;
[System.Serializable]
public class ItemData
{
    public GameObject prefab;
    public int weight;
}

public class EnemyBase : MonoBehaviour
{

    [SerializeField]
    protected ItemData[] itemDatas;

    protected float damage = 1;

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerHP>().TakeDamage(damage);
            Destroy(gameObject);
        }
    }

    public virtual void OnDie()
    {
        Destroy(gameObject);
    }
}

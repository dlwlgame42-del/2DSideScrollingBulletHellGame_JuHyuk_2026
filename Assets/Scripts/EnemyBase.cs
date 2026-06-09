using UnityEngine;

public class EnemyBase : MonoBehaviour
{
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

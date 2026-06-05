using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField]
    private float damage = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerHP>().TakeDamage(damage);
            Destroy(gameObject);
        }
    }

    public void OnDie()
    {
        Destroy(gameObject);
    }
}

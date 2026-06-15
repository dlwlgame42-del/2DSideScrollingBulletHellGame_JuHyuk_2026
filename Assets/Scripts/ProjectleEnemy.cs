using UnityEngine;

public class ProjectileEnemy : MonoBehaviour
{
    [SerializeField]
    private float damage;

    public void Setup(float damage = 1f)
    {
        this.damage = damage;
    }

    private Movement2D movement;

    private void Awake() 
    {
        movement = GetComponent<Movement2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerHP>().TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}

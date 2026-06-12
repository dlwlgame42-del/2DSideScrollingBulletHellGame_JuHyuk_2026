using UnityEngine;

public class ProjectileEnemy : MonoBehaviour
{
    [SerializeField]
    private float projectileDamage = 1.5f;

    private Movement2D movement;

    private void Awake() 
    {
        movement = GetComponent<Movement2D>();
    }

    private void Update()
    {
        movement.MoveTo(Vector3.left);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerHP>().TakeDamage(projectileDamage);
            Destroy(gameObject);
        }
    }
}

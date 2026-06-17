using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField]
    private float rotateSpeed = 1080f;
    [SerializeField]
    private float projectileDamage = 1;

    private Movement2D movement;

    private void Awake()
    {
        movement = GetComponent<Movement2D>();
    }

    private void Update()
    {
        transform.Rotate(0, 0, rotateSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            collision.GetComponent<EnemyHP>().TakeDamage(projectileDamage);
            Destroy(gameObject);
        }
    }
}

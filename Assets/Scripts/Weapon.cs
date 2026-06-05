using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField]
    private GameObject projectilePrefab;
    [SerializeField]
    private float attackRate = 0.1f;
    [SerializeField]
    private float projectileDamage = 1;

    private float lastAttackTime = 0;

    public void WeaponAction()
    {
        if(Time.time - lastAttackTime > attackRate)
        {
            Instantiate(projectilePrefab, transform.position, Quaternion.identity);

            lastAttackTime = Time.time;
        }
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

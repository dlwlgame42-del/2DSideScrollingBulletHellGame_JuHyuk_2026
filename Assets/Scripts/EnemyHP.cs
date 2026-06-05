using UnityEngine;

public class EnemyHP : MonoBehaviour
{
    [SerializeField]
    private float maxHP = 4f;
    private float currentHP;

    public float MaxHP => maxHP;
    public float CurrentHP => currentHP;

    private Enemy enemy;
    private void Awake()
    {
        currentHP = maxHP;
        enemy = GetComponent<Enemy>();
    }

    public void TakeDamage(float damage)
    {
        currentHP = currentHP - damage > 0 ? currentHP - damage : 0;

        if (currentHP <= 0)
        {
            enemy.OnDie();
        }
    }
}

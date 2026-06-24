using System.Collections;
using UnityEngine;

public class EnemyHP : MonoBehaviour
{
    [SerializeField]
    private float maxHP = 4f;
    private float currentHP;

    private SpriteRenderer spriteRenderer;
    private Color originColor;
    public float MaxHP => maxHP;
    public float CurrentHP => currentHP;

    private EnemyBase enemy;
    private void Awake()
    {
        enemy = GetComponent<EnemyBase>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        originColor = spriteRenderer.color;
        currentHP = maxHP;
    }

    public void SetMaxHP(float hp)
    {
        maxHP = hp;
        currentHP = hp;
    }

    public void TakeDamage(float damage)
    {
        currentHP = currentHP - damage > 0 ? currentHP - damage : 0;


        StopCoroutine(nameof(HitAnimation));
        StartCoroutine(nameof(HitAnimation));

        if (currentHP <= 0)
        {
            enemy.OnDie();
        }
    }

    private IEnumerator HitAnimation()
    {
        if (enemy is Boss boss && boss.isRaged) 
            yield break;

        spriteRenderer.color = Color.red;

        yield return new WaitForSeconds(0.1f);

        spriteRenderer.color = originColor;
    }
}

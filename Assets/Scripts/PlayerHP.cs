using System.Collections;
using UnityEngine;

public class PlayerHP : MonoBehaviour
{
    [SerializeField]
    private float maxHP = 10;
    private float currentHP;

    private SpriteRenderer spriteRenderer;
    private Color originColor;

    public float MaxHP => maxHP;
    public float CurrentHP => currentHP;

    private void Awake()
    {
        currentHP = maxHP;
        spriteRenderer = GetComponent<SpriteRenderer>();
        originColor = spriteRenderer.color;
    }

    public void TakeDamage(float damage)
    {
        currentHP = currentHP - damage > 0 ? currentHP - damage : 0;

        StopCoroutine(nameof(HitAnimation));
        StartCoroutine(nameof(HitAnimation));

        if(currentHP <= 0)
        {
            Debug.Log("end");
        }
    }

    public void GetHeart()
    {
        currentHP = Mathf.Min(currentHP + 3, maxHP);
    }

    private IEnumerator HitAnimation()
    {
        spriteRenderer.color = Color.red;

        yield return new WaitForSeconds(0.1f);

        spriteRenderer.color = originColor;
    }

}

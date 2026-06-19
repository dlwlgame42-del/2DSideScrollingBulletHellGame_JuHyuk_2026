using System.Collections;
using UnityEngine;

public class PlayerHP : MonoBehaviour
{
    [SerializeField]
    private float maxHP = 10;
    private float currentHP;

    private PlayerController playerController;
    private SpriteRenderer spriteRenderer;
    private Color originColor;

    public float MaxHP => maxHP;
    public float CurrentHP => currentHP;

    private Weapon weapon;

    private bool isInvincible = false;
    private Coroutine starCoroutine;

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        currentHP = maxHP;
        spriteRenderer = GetComponent<SpriteRenderer>();
        originColor = spriteRenderer.color;
        weapon = GetComponent<Weapon>();
    }

    public void TakeDamage(float damage)
    {
        if (isInvincible)
        {
            return;
        }

        currentHP = currentHP - damage > 0 ? currentHP - damage : 0;

        StopCoroutine(nameof(HitAnimation));
        StartCoroutine(nameof(HitAnimation));

        if(currentHP <= 0)
        {
            playerController.GameOver();
        }
    }

    public void GetHeart()
    {
        currentHP = Mathf.Min(currentHP + 3, maxHP);
    }

    public void GetPowerUp()
    {
        weapon.PowerUp();
    }

    public void GetStar()
    {
        if (starCoroutine != null)
        {
            StopCoroutine(starCoroutine);
        }
        starCoroutine = StartCoroutine(StarRoutine());
    }

    private IEnumerator StarRoutine()
    {
        isInvincible = true;
        float itemtimer = 0f;
        float blinktimer = 0f;
        while(itemtimer < 5f)
        {
            itemtimer += Time.deltaTime;
            blinktimer += Time.deltaTime;

            if (blinktimer >= 0.1f)
            {
                Color color = spriteRenderer.color;
                color.a = color.a < 0.5f ? 1f : 0.3f;
                spriteRenderer.color = color;

                blinktimer = 0f;
            }
            yield return null;
        }

        Color endcolor = spriteRenderer.color;
        endcolor.a = 1f;
        spriteRenderer.color = endcolor;

        isInvincible = false;
        starCoroutine = null;
    }
    

    private IEnumerator HitAnimation()
    {
        spriteRenderer.color = Color.red;

        yield return new WaitForSeconds(0.1f);

        spriteRenderer.color = originColor;
    }

}

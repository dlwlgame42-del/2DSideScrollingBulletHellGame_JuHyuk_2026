using UnityEngine;

public class PlayerHP : MonoBehaviour
{
    [SerializeField]
    private float maxHP = 10;
    private float currentHP;

    public float MaxHP => maxHP;
    public float CurrentHP => currentHP;

    private void Awake()
    {
        currentHP = maxHP;
    }

    public void TakeDamage(float damage)
    {
        currentHP = currentHP - damage > 0 ? currentHP - damage : 0;

        if(currentHP <= 0)
        {
            Debug.Log("end");
        }
    }
}

using System;
using System.Collections;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public enum AttackType { Attack01 = 0, Attack02, Attack03}

public class BossWeapon : MonoBehaviour
{
    [SerializeField]
    private GameObject projectileprefab;
    [SerializeField]
    private float damage = 1;
    public bool isAttacking { get; private set; }
    public float attackRate;
    private Boss boss;
    private float ragedSpeed=1f;

    private void Awake()
    {
        boss = GetComponent<Boss>();
    }

    private void Update()
    {
        ragedSpeed = boss.isRaged ? 2f : 1f;
    }

    public void StartAttack(AttackType attackType)
    {
        StartCoroutine(attackType.ToString());
    }

    public void StopAttack(AttackType attackType)
    {
        StopCoroutine(attackType.ToString());
    }

    private IEnumerator Attack01()
    {
        attackRate = boss.AttackRate;
        int count = 30;

        float angle = 30;
        float x = Mathf.Cos(angle * Mathf.Deg2Rad);
        float y = Mathf.Sin(angle * Mathf.Deg2Rad);

        isAttacking = true;
        for (int i = 0; i < count; i++)
        {
            SpawnProjectile(transform.position, new Vector3(-x, y, 0)* ragedSpeed);
            SpawnProjectile(transform.position, Vector3.left * ragedSpeed);
            SpawnProjectile(transform.position, new Vector3(-x, -y, 0) * ragedSpeed);

            yield return new WaitForSeconds(attackRate);
        }
        isAttacking = false;
    }

    private IEnumerator Attack02()
    {
        attackRate = boss.AttackRate;
        float angle = 30;
        float weightAngle = 10;
        int projectileCount = Mathf.FloorToInt(360 / angle);
        int count = 30;


        isAttacking = true;
        for (int i = 0; i < count; i++)
        {
            for(int j = 0; j < projectileCount; j++)
            {
                float radAngle = (weightAngle * i + angle * j) * Mathf.Deg2Rad;
                float x = Mathf.Cos(radAngle);
                float y = Mathf.Sin(radAngle);
                SpawnProjectile(transform.position, new Vector3(x, y, 0) * ragedSpeed);
            }

            yield return new WaitForSeconds(attackRate);
        }

        isAttacking = false;
    }

    private IEnumerator Attack03()
    {
        attackRate = boss.AttackRate;
        float angle = 30;
        float attackAngle = 180;
        float weightAngle = 10;
        int count = 50;
        bool isup = true;


        isAttacking = true;
        for (int i = 0; i < count; i++)
        {
            if (isup)
            {
                attackAngle += weightAngle;

                if (attackAngle >= 180 + angle) isup = false;
            }
            else
            {
                attackAngle -= weightAngle;

                if (attackAngle <= 180 - angle) isup = true;
            }

            float x = Mathf.Cos(attackAngle * Mathf.Deg2Rad);
            float y = Mathf.Sin(attackAngle * Mathf.Deg2Rad);
            SpawnProjectile(transform.position, new Vector3(x, y, 0) * ragedSpeed);

            yield return new WaitForSeconds(attackRate);
        }

        isAttacking = false;
    }


    private void SpawnProjectile(Vector3 position, Vector3 direction)
    {
        GameObject clone = EnemyProjectilePool.Instance.GetProjectile();
        clone.transform.position = position;
        clone.transform.rotation = Quaternion.identity;
        clone.GetComponent<Movement2D>().MoveTo(direction);
        clone.GetComponent<ProjectileEnemy>().Setup(damage);
    }
    public void StopAllAttack()
    {
        StopAllCoroutines();
        isAttacking = false;
    }
}

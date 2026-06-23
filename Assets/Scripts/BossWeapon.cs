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
        int count = 30;

        float angle = 30;
        float x = Mathf.Cos(angle * Mathf.Deg2Rad);
        float y = Mathf.Sin(angle * Mathf.Deg2Rad);

        isAttacking = true;
        for (int i = 0; i < count; i++)
        {
            SpawnProjectile(transform.position, new Vector3(-x, y, 0));
            SpawnProjectile(transform.position, Vector3.left);
            SpawnProjectile(transform.position, new Vector3(-x, -y, 0));

            yield return new WaitForSeconds(attackRate);
        }
        isAttacking = false;
    }

    private IEnumerator Attack02()
    {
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
                SpawnProjectile(transform.position, new Vector3(x, y, 0));
            }

            yield return new WaitForSeconds(attackRate);
        }

        isAttacking = false;
    }

    private IEnumerator Attack03()
    {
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
            SpawnProjectile(transform.position, new Vector3(x, y, 0));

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
}

using UnityEngine;

public class EnemyProjectile : EnemyBase
{
    [SerializeField]
    private GameObject projectilePrefab;
    [SerializeField]
    private float attackRate = 1.5f;
    private float lastAttackTime = 0f;

    private Vector3 direction = Vector3.zero;
    private float firsty = 0f;
    private bool isup=true;

    protected override void Awake()
    {
        base.Awake();
        firsty = transform.position.y;
    }

    private void Update()
    {
        if(Time.time - lastAttackTime >= attackRate)
        {
            GameObject clone = EnemyProjectilePool.Instance.GetProjectile();
            clone.transform.position = transform.position;
            clone.transform.rotation = Quaternion.identity;
            clone.GetComponent<Movement2D>().MoveTo(Vector3.left);
            lastAttackTime = Time.time;
        }

        if (isup) direction = new Vector3(-1, 1, 0);
        else direction = new Vector3(-1, -1, 0);

        if (transform.position.y >= firsty + 1.5) isup = false;
        if (transform.position.y <= firsty - 1.5) isup = true;

        movement.MoveTo(direction);
    }
}

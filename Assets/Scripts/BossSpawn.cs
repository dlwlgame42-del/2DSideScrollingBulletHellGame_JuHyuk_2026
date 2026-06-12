using UnityEngine;

public class BossSpawn : EnemyBase
{
    private Movement2D movement;

    private void Awake()
    {
        movement = GetComponent<Movement2D>();
    }

    private void Update()
    {
        if(transform.position.x <= 5)
        {
            movement.MoveTo(Vector3.zero);
        }
    }
}

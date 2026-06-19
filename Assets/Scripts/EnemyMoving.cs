using UnityEngine;

public class EnemyMoving : EnemyBase
{
    private Vector3 direction = Vector3.zero;


    private void Update()
    {
        direction = new Vector3(-1, Mathf.Sin(transform.position.x), 0);
        movement.MoveTo(direction);
    }   
}
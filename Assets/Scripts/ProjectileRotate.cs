using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField]
    private float rotateSpeed = 720f;

    private Movement2D movement;

    private void Awake()
    {
        movement = GetComponent<Movement2D>();
    }

    private void Update()
    {
        transform.Rotate(0, 0, rotateSpeed * Time.deltaTime);
    }
}

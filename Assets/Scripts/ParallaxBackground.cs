using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    [SerializeField]
    private Transform target;
    [SerializeField]
    private float scrollAmount = 19.2f;
    [SerializeField]
    private float moveSpeed = 3f;
    [SerializeField]
    private Vector3 moveDirection = Vector3.left;

    private void Update()
    {
        transform.position += moveSpeed * moveDirection * Time.deltaTime;
        
        if(transform.position.x <= -scrollAmount) 
        {
            transform.position = target.position - moveDirection * scrollAmount;
        }
    }
}

using UnityEngine;
// 움직이게 하는 컴포넌트
public class Movement2D : MonoBehaviour
{
    [SerializeField]
    public float moveSpeed = 0;
    [SerializeField]
    public Vector3 moveDirection = Vector3.zero;

    private void Update()
    {
        transform.position += moveDirection * moveSpeed * Time.deltaTime;
    }

    public void MoveTo(Vector3 direction) 
    {
        moveDirection = direction;
    }
}
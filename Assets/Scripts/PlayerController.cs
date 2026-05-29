using UnityEngine;
// Player 움직임을 제어
public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private KeyCode fireKeyCode = KeyCode.Space;

    private Movement2D movement;
    
    private void Awake()
    {
        movement = GetComponent<Movement2D>();
    }

    private void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        movement.MoveTo(new Vector3(x, y, 0));
    }
}

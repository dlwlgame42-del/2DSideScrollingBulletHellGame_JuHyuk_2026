using UnityEngine;
// Player 움직임을 제어
public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private StageData stageData;

    [SerializeField]
    private KeyCode fireKeyCode = KeyCode.Space;

    private Movement2D movement;
    private Weapon weapon;
    
    private void Awake()
    {
        movement = GetComponent<Movement2D>();
        weapon = GetComponent<Weapon>();
    }

    private void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        movement.MoveTo(new Vector3(x, y, 0));

        if (Input.GetKey(fireKeyCode))
        {
            weapon.WeaponAction();
        }
    }

    private void LateUpdate()
    {
        transform.position = new Vector3(Mathf.Clamp(transform.position.x, stageData.MovingMin.x, stageData.MovingMax.x),
                                        Mathf.Clamp(transform.position.y, stageData.MovingMin.y, stageData.MovingMax.y),0);
    }
}

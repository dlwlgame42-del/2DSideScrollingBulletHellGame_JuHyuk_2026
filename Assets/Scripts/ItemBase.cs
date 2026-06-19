using UnityEngine;

public class ItemBase : MonoBehaviour
{
    protected Movement2D movement;

    [SerializeField]
    protected AudioClip audioClip;

    protected virtual void Awake()
    {
        movement = GetComponent<Movement2D>();
        movement.MoveTo(Vector3.left);
        movement.moveSpeed = 0.5f;
    }


    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            ItemEffect(collision);
            AudioSource.PlayClipAtPoint(audioClip, Vector3.zero);
            Destroy(gameObject);
        }
    }

    protected virtual void ItemEffect(Collider2D collision)
    {

    }
}

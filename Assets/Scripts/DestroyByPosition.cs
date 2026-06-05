using UnityEngine;

public class DestroyByPosition : MonoBehaviour
{
    [SerializeField]
    private StageData stage;

    private void Update()
    {
        if(transform.position.x < stage.LimitMin.x || transform.position.x > stage.LimitMax.x)
        {
            Destroy(gameObject);
        }
        
        if (transform.position.y < stage.LimitMin.y || transform.position.y > stage.LimitMax.y)
        {
            Destroy(gameObject);
        }
    }
}

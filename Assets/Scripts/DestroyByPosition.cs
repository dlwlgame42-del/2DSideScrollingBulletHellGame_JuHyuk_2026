using UnityEngine;

public class DestroyByPosition : MonoBehaviour
{
    private void Update()
    {
        if (transform.position.x < StageManager.LimitMin.x ||
            transform.position.x > StageManager.LimitMax.x ||
            transform.position.y < StageManager.LimitMin.y ||
            transform.position.y > StageManager.LimitMax.y)
        {
            gameObject.SetActive(false);
        }
    }
}

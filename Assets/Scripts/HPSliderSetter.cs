using UnityEngine;

public class HPSliderSetter : MonoBehaviour
{
    [SerializeField]
    private Vector3 distance = Vector3.down * 100;
    private Camera mainCamera;
    private Transform target;
    private RectTransform rectTransform;

    public void Setup(Transform target)
    {
        mainCamera = Camera.main;
        this.target = target;
        rectTransform = GetComponent<RectTransform>();
    }

    private void LateUpdate()
    {
        if(target == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 screenPosition = mainCamera.WorldToScreenPoint(target.position);
        rectTransform.position = screenPosition+distance;
    }
}

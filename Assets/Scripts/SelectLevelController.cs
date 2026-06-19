using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

public class SelectLevelController : MonoBehaviour
{
    [SerializeField]
    private GameObject stageButtonPrefab;
    [SerializeField]
    private Transform parent;

    private void Start()
    {
        int clearStage = PlayerPrefs.GetInt("ClearStage", 1);

        Vector2 start = new Vector2(-400, 150);
        Vector2 current = Vector2.zero;

        for (int i = 0 ; i <10; i++)
        {
            current = start + new Vector2((i%5)*200, (i / 5) * -300);
            GameObject clone = Instantiate(stageButtonPrefab, parent);
            clone.GetComponent<RectTransform>().anchoredPosition = current;

            bool islock = i+1 > clearStage+1;

            clone.GetComponent<StageButton>().Setup(i+1, islock);
        }
    }

}

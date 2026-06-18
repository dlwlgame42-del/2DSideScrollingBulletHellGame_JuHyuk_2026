using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StageButton : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI textStage;
    [SerializeField]
    private Image imageLock;
    [SerializeField]
    private Button button;

    private int stageNum;

    public void Setup(int stageNUM, bool islock)
    {
        this.stageNum = stageNUM;

        textStage.text = stageNum.ToString();

        imageLock.gameObject.SetActive(islock);

        button.interactable = !islock;
    }

    public void OnClick()
    {
        if (!button.interactable)
        {
            return;
        }

        Utils.LoadScene($"Stage{stageNum}");
    }
}

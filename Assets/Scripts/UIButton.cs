using UnityEngine;
using UnityEngine.Apple.ReplayKit;
using UnityEngine.SceneManagement;

public enum ButtonType { Replay, Play, SelectLevel, Close, NextLevel}

public class UIButton : MonoBehaviour
{
    [SerializeField]
    private ButtonType buttonType;
    
    public void OnClick()
    {
        switch (buttonType) 
        {
            case ButtonType.Replay:
                Utils.LoadScene();
                break;
            case ButtonType.Play:
                GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>().Pause(false);
                break;
            case ButtonType.SelectLevel:
                Utils.LoadScene(SceneNames.SelectLevel);
                break;
            case ButtonType.Close:
                Utils.LoadScene(SceneNames.Intro);
                break;
            case ButtonType.NextLevel:
                int maxStage = 10;
                string sceneName = SceneManager.GetActiveScene().name;
                int stageNum = int.Parse(sceneName.Replace("Stage", ""));
                if (stageNum < maxStage)
                {
                    Utils.LoadScene($"Stage{stageNum + 1}");
                }
                break;
        }
    }
}

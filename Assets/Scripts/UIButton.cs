using UnityEngine;
using UnityEngine.Apple.ReplayKit;

public enum ButtonType { Replay, Play, Close}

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
            case ButtonType.Close:
                Utils.LoadScene(SceneNames.Intro);
                break;

        }
    }
}

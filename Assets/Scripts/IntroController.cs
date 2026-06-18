using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class IntroController : MonoBehaviour
{
    [SerializeField]
    private Button startButton;

    public void LoadSelectLevel()
    {
        Utils.LoadScene(SceneNames.SelectLevel);
    }
    
}

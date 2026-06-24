using UnityEngine;
using UnityEngine.SceneManagement;

public class StageManager : MonoBehaviour
{
    [SerializeField]
    private StageDatabase database;
    public static StageManager Instance { get; private set; }
    public static Vector2 LimitMin;
    public static Vector2 LimitMax;

    public StageData CurrentStageData { get; private set; }

    private void Awake()
    {
        Instance = this;

        string sceneName = SceneManager.GetActiveScene().name;

        int stageNum =
            int.Parse(sceneName.Replace("Stage", ""));

        CurrentStageData = database.stages[stageNum - 1];

        LimitMin = CurrentStageData.LimitMin;
        LimitMax = CurrentStageData.LimitMax;
    }
}

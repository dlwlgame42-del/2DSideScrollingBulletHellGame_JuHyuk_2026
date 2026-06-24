using UnityEngine;

[CreateAssetMenu]
public class StageData : ScriptableObject
{
    [Header("BOSS")]
    [SerializeField]
    public GameObject BossPrefab;
    [SerializeField]
    public float BossHP;
    [SerializeField]
    public float RagedHP;

    [Header("ENEMY")]
    [SerializeField]
    public int EnemyCount = 30;
    [SerializeField]
    public float EnemySpawnTime = 2f;
    [SerializeField]
    public EnemySpawnData[] EnemySpawnDatas;

    [Header("STAGE_SIZE")]
    [SerializeField]
    private Vector2 movingMin;
    [SerializeField]
    private Vector2 movingMax;
    [SerializeField]
    private Vector2 limitMin;
    [SerializeField]
    private Vector2 limitMax;

    public Vector2 MovingMin => movingMin;
    public Vector2 MovingMax => movingMax;
    public Vector2 LimitMin => limitMin;
    public Vector2 LimitMax => limitMax;
}

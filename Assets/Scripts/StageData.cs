using UnityEngine;

[CreateAssetMenu]
public class StageData : ScriptableObject
{
    [Header("StageSize")]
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

    [Header("ENEMY")]
    [SerializeField]
    public EnemySpawnData[] EnemySpawnDatas;
    [SerializeField]
    public int EnemyCount = 30;
    [SerializeField]
    public float EnemySpawnTime = 2f;
}

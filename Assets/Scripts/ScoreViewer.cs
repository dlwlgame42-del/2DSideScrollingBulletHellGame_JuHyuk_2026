using TMPro;
using UnityEngine;

public enum ScoreBoard { Playing, Clear}

public class ScoreViewer : MonoBehaviour
{
    [SerializeField]
    private ScoreBoard board;
    [SerializeField]
    private PlayerController playerController;
    private TextMeshProUGUI textScore;

    private void Awake()
    {
        textScore = GetComponent<TextMeshProUGUI>();
    }

    private void Update()
    {
        switch (board)
        {
            case ScoreBoard.Playing:
                textScore.text = $"SCORE {playerController.Score}";
                break;
            case ScoreBoard.Clear:
                textScore.text = $"SCORE\n{playerController.Score}";
                break;

        }
    }
}

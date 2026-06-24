using System.Collections;
using UnityEngine;
// Player 움직임을 제어
public class PlayerController : MonoBehaviour
{
    private StageData stageData;
    [SerializeField]
    private GameObject player;
    [SerializeField]
    private GameObject playerHPSliderPrefab;
    [SerializeField]
    private Transform canvasTransform;

    [SerializeField]
    private KeyCode fireKeyCode = KeyCode.Space;

    [SerializeField]
    private GameObject scoreboard;

    [SerializeField]
    private GameObject fadeScreen;
    [SerializeField]
    private GameObject pause;
    [SerializeField]
    private GameObject clear;
    [SerializeField]
    private GameObject gameover;

    [SerializeField]
    private GameObject hpSliderRoot;

    private Movement2D movement;
    private Weapon weapon;

    private int score = 0;
    public int Score
    {
        set => score = Mathf.Max(0, value);
        get => score;
    }

    private void Awake()
    {
        stageData = StageManager.Instance.CurrentStageData;
        movement = GetComponent<Movement2D>();
        weapon = GetComponent<Weapon>();
        SpawnPlayerHPSlider(player);
    }

    private void Update()
    {

        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        movement.MoveTo(new Vector3(x, y, 0));

        if (Input.GetKey(fireKeyCode))
        {
            weapon.WeaponAction();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Pause(true);
        }

        
    }
    public void Pause(bool value)
    {
        Fade(value);
        pause.SetActive(value);
    }
    public void Clear()
    {
        StartCoroutine(ClearRoutine(1.5f));
    }
    private IEnumerator ClearRoutine(float delay)
    {
        yield return new WaitForSeconds(delay);

        Fade(true);
        clear.SetActive(true);
    }
    public void GameOver()
    {
        StartCoroutine(GameOverRoutine(1.5f));
    }
    private IEnumerator GameOverRoutine(float delay)
    {
        yield return new WaitForSeconds(delay);

        Fade(true);
        gameover.SetActive(true);
        Destroy(player);
    }
    public void Fade(bool value)
    {
        fadeScreen.SetActive(value);
        Time.timeScale = value ? 0f : 1f;

        scoreboard.SetActive(!value);
        hpSliderRoot.SetActive(!value);
        
    }


    private void LateUpdate()
    {
        transform.position = new Vector3(Mathf.Clamp(transform.position.x, stageData.MovingMin.x, stageData.MovingMax.x),
                                        Mathf.Clamp(transform.position.y, stageData.MovingMin.y, stageData.MovingMax.y),0);
    }

    private void SpawnPlayerHPSlider(GameObject player)
    {
        GameObject slider = Instantiate(playerHPSliderPrefab);
        slider.transform.SetParent(canvasTransform);
        slider.transform.localScale = Vector3.one;

        slider.GetComponent<HPSliderSetter>().Setup(player.transform);
        slider.GetComponent<PlayerHPViewer>().Setup(player.GetComponent<PlayerHP>());
    }
}

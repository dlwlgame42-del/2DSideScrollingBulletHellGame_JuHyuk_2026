using UnityEngine;
// Player 움직임을 제어
public class PlayerController : MonoBehaviour
{
    [SerializeField]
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
    private bool isfade = false;
    [SerializeField]
    private GameObject pause;
    private bool ispause = false;
    [SerializeField]
    private GameObject clear;
    private bool isClear = false;
    [SerializeField]
    private GameObject gameover;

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
        movement = GetComponent<Movement2D>();
        weapon = GetComponent<Weapon>();
        SpawnPlayerHPSlider(player);
    }

    private void Update()
    {
        if (!isfade)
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
    }
    public void Pause(bool isPause)
    {
        ispause = isPause;
        isfade = isPause;
        Fade(isfade);
        pause.SetActive(isPause);
    }
    public void Clear()
    {
        isfade = true;
        Fade(true);
        clear.SetActive(true);

    }
    public void GameOver()
    {
        isfade = true;
        Fade(true);
        gameover.SetActive(true);
        Destroy(player);
    }
    public void Fade(bool value)
    {
        fadeScreen.SetActive(value);
        scoreboard.SetActive(value);
        GameObject[] hpSliders = GameObject.FindGameObjectsWithTag("HPSlider");
        foreach(GameObject slider in hpSliders)
        {
            slider.SetActive(!value);
        }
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

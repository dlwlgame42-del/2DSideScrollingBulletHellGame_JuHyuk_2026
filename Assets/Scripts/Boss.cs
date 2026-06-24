using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum BossState { None = -1, MoveToSpawnPoint=0, EndPhase, Raged}
public enum BossPhase { Phase01, Phase02, Phase03}

public class Boss : EnemyBase
{
    [SerializeField]
    private Vector3 BossSpawnPoint = new Vector3(5,0,0);
    private BossState bossState = BossState.None;
    private BossPhase bossPhase;
    private EnemyHP HP;

    [SerializeField]
    public float AttackRate = 1f;
    private float ragedHP;
    private BossWeapon bossWeapon;
    private SpriteRenderer spriteRenderer;

    private bool isDead = false;
    public bool isRaged = false;

    private int phaseCount = System.Enum.GetValues(typeof(BossPhase)).Length;

    protected override void Awake()
    {
        base.Awake();
        HP = GetComponent<EnemyHP>();
        HP.SetMaxHP(stageData.BossHP);
        ragedHP = stageData.RagedHP;
        spriteRenderer = GetComponent<SpriteRenderer>();
        bossWeapon = GetComponent<BossWeapon>();
    }

    private void Update()
    {
        if (!isRaged && HP.CurrentHP / HP.MaxHP <= ragedHP / 100f)
        {
            isRaged = true;
            AttackRate /= 2;
            bossWeapon.attackRate = AttackRate;
            bossWeapon.StopAllAttack();
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            ChangeState(BossState.Raged);
        }
    }

    private void OnEnable()
    {
        ChangeState(BossState.MoveToSpawnPoint);
    }

    public void ChangeState(BossState newState)
    {
        if(bossState != BossState.None)
        {
            StopAllCoroutines();
        }
        bossState = newState;
        StartCoroutine(bossState.ToString());
    }

    public void ChangePhase(BossPhase phase)
    {
        StopCoroutine(bossPhase.ToString());
        bossPhase = phase;
        StartCoroutine(bossPhase.ToString());
    }

    private void ChangeRandomPhase()
    {
        int random = Random.Range(0, phaseCount);

        ChangePhase((BossPhase)random);
    }
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerController>().GameOver();
        }
    }
    public override void OnDie()
    {
        if (isDead) return;
        isDead = true;
        string sceneName = SceneManager.GetActiveScene().name;
        int stageNum = int.Parse(sceneName.Replace("Stage", ""));
        int clearStage = PlayerPrefs.GetInt("ClearStage", 0);
        if (stageNum > clearStage)
        {
            PlayerPrefs.SetInt("ClearStage", stageNum);
            PlayerPrefs.Save();
        }

        GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>().Clear();
        base.OnDie();
    }

    private IEnumerator MoveToSpawnPoint()
    {
        movement.MoveTo(Vector3.left);

        while (true)
        {
            if (transform.position.x <= BossSpawnPoint.x)
            {
                movement.MoveTo(Vector3.zero);
                ChangeRandomPhase();
                yield break;
            }
            yield return null;
        }
    }

    private IEnumerator EndPhase()
    {
        float waitTime = 0f;
        while (Vector3.Distance(transform.position, BossSpawnPoint) > 0.1f)
        {
            Vector3 distance = (BossSpawnPoint - transform.position).normalized;

            movement.MoveTo(distance);

            waitTime += Time.deltaTime;

            yield return null;
        }

        movement.MoveTo(Vector3.zero);

        while (waitTime < 3f)
        {
            waitTime += Time.deltaTime;

            yield return null;
        }

        ChangeRandomPhase();
    }

    private IEnumerator Raged()
    {
        Color startColor = spriteRenderer.color;
        Color endColor = Color.red;

        Vector3 startScale = transform.localScale;
        Vector3 endScale = startScale * 1.2f;

        float timer = 0f;
        float changeTime = 2f;

        while (timer < changeTime)
        {
            timer += Time.deltaTime;
            float t = timer / changeTime;

            spriteRenderer.color = Color.Lerp(startColor, endColor, t);
            transform.localScale = Vector3.Lerp(startScale, endScale, t);

        yield return null;
        }
        ChangeState(BossState.EndPhase);
    }

    private IEnumerator Phase01()
    {
        bossWeapon.StartAttack(AttackType.Attack01);
        movement.MoveTo(Vector3.up);

        while (bossWeapon.isAttacking)
        {
            if (transform.position.y >= 5)
            {
                movement.MoveTo(Vector3.down);
            }
            else if (transform.position.y <= -5)
            {
                movement.MoveTo(Vector3.up);
            }
            yield return null;
        }

        bossWeapon.StopAttack(AttackType.Attack01);
        ChangeState(BossState.EndPhase);
    }

    private IEnumerator Phase02()
    {
        bossWeapon.StartAttack(AttackType.Attack02);
        movement.MoveTo(Vector3.zero);

        while (bossWeapon.isAttacking)
        {
            yield return null;
        }

        bossWeapon.StopAttack(AttackType.Attack02);
        ChangeState(BossState.EndPhase);
    }
    private IEnumerator Phase03()
    {
        bossWeapon.StartAttack(AttackType.Attack03);
        movement.MoveTo(Vector3.down);

        while (bossWeapon.isAttacking)
        {
            if (transform.position.y >= 2)
            {
                movement.MoveTo(Vector3.down);
            }
            else if (transform.position.y <= -2)
            {
                movement.MoveTo(Vector3.up);
            }
            yield return null;
        }

        bossWeapon.StopAttack(AttackType.Attack03);
        ChangeState(BossState.EndPhase);
    }
}

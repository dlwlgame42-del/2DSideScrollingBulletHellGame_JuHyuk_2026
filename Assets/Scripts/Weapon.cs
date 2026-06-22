using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField]
    private GameObject projectilePrefab;
    [SerializeField]
    private float attackRate = 0.1f;

    private AudioSource audioSource;
    private float lastAttackTime = 0;
    private int attackLevel = 1;
    private int maxLevel = 3;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void WeaponAction()
    {
        if(Time.time - lastAttackTime > attackRate)
        {
            AttackLevel();
            audioSource.Play();
            lastAttackTime = Time.time;
        }
    }

    public void PowerUp()
    {
        attackLevel = Mathf.Min(attackLevel+1, maxLevel);
    }

    private void AttackLevel()
    {
        GameObject clone = null;
        Vector3 position = Vector3.zero;
        Vector3 direction = Vector3.right;

        switch(attackLevel) 
        {
            case 1:
                clone = PlayerProjectilePool.Instance.GetProjectile();
                clone.transform.position = transform.position;
                clone.transform.rotation = Quaternion.identity;
                clone.GetComponent<Movement2D>().MoveTo(direction);
                break;
            case 2:
                position = transform.position + Vector3.up*0.2f;
                clone = PlayerProjectilePool.Instance.GetProjectile();
                clone.transform.position = position;
                clone.transform.rotation = Quaternion.identity;
                clone.GetComponent<Movement2D>().MoveTo(direction);

                position = transform.position + Vector3.down * 0.2f;
                clone = PlayerProjectilePool.Instance.GetProjectile();
                clone.transform.position = position;
                clone.transform.rotation = Quaternion.identity;
                clone.GetComponent<Movement2D>().MoveTo(direction);
                break;
            case 3:
                float angle = 20;
                float x = Mathf.Cos(angle * Mathf.Deg2Rad);
                float y = Mathf.Sin(angle * Mathf.Deg2Rad);

                position = transform.position + Vector3.up * 0.2f;
                clone = PlayerProjectilePool.Instance.GetProjectile();
                clone.transform.position = position;
                clone.transform.rotation = Quaternion.identity;
                clone.GetComponent<Movement2D>().MoveTo(new Vector3(x, y, 0));

                position = transform.position;
                clone = PlayerProjectilePool.Instance.GetProjectile();
                clone.transform.position = position;
                clone.transform.rotation = Quaternion.identity;
                clone.GetComponent<Movement2D>().MoveTo(direction);

                position = transform.position + Vector3.down * 0.2f;
                clone = PlayerProjectilePool.Instance.GetProjectile();
                clone.transform.position = position;
                clone.transform.rotation = Quaternion.identity;
                clone.GetComponent<Movement2D>().MoveTo(new Vector3(x, -y, 0));
                break;
        }
    }
}

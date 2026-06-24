using System.Collections.Generic;
using UnityEngine;

public class PlayerProjectilePool : MonoBehaviour
{
    public static PlayerProjectilePool Instance;

    [SerializeField]
    private GameObject projectilePrefab;

    [SerializeField]
    private int poolSize = 50;

    private Queue<GameObject> pool = new Queue<GameObject>();

    private void Awake()
    {

        if (StageManager.Instance != null)
            Debug.Log(StageManager.Instance.CurrentStageData);
        Instance = this;

        for(int i = 0; i < poolSize; i++) 
        {
            GameObject projectile = Instantiate(projectilePrefab);
            projectile.SetActive(false);

            pool.Enqueue(projectile);
        }
    }
    
    public GameObject GetProjectile()
    {
        if(pool.Count > 0)
        {
            GameObject projectile = pool.Dequeue();
            projectile.SetActive(true);
            return projectile;
        }
        GameObject newProjectile = Instantiate(projectilePrefab);

        return newProjectile;
    }

    public void ReturnProjectile(GameObject projectile)
    {
        projectile.SetActive(false);
        pool.Enqueue(projectile);
    }
}

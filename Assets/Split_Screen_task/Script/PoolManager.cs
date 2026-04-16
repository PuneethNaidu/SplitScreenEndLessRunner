using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance;

    public GameObject obstaclePrefab;
    public GameObject collectiblePrefab;

    public int poolSize = 10;

    private bool gameStarted;
    private List<GameObject> obstaclePool = new List<GameObject>();
    private List<GameObject> collectiblePool = new List<GameObject>();

    void Awake()
    {
        Instance = this;
    }
    void OnEnable()
    {
        GameManager.OnGameStarted += InitPool;
    }

    void OnDisable()
    {
        GameManager.OnGameStarted -= InitPool;
    }

    void InitPool()
    {
        if (obstaclePool.Count == 0)
            CreatePool();
    }
    public void CreatePool()
    {
        // Create obstacle pool
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(obstaclePrefab);
            obj.SetActive(false);
            obstaclePool.Add(obj);
        }

        // Create collectible pool
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(collectiblePrefab);
            obj.SetActive(false);
            collectiblePool.Add(obj);
        }
    }

    public GameObject GetObstacle()
    {
        foreach (var obj in obstaclePool)
        {
            if (!obj.activeInHierarchy)
                return obj;
        }
        return null;
    }

    public GameObject GetCollectible()
    {
        foreach (var obj in collectiblePool)
        {
            if (!obj.activeInHierarchy)
                return obj;
        }
        return null;
    }
}
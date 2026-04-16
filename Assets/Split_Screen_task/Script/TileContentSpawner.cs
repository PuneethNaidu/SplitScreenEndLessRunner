using System.Collections.Generic;
using UnityEngine;

public class TileContentSpawner : MonoBehaviour
{
    public Transform[] obstaclePoints;
    public Transform[] collectiblePoints;

    private List<GameObject> spawnedObjects = new List<GameObject>();

    void OnEnable()
    {
        spawnedObjects.Clear();
        GameManager.OnGameStarted += SpawnContent;
        if (GameManager.GameHasStarted)
        {
            SpawnContent();
        }
    }
    void SpawnContent()
    {
        foreach (var point in obstaclePoints)
        {
            if (Random.value < 0.6f)
            {
                var obj = PoolManager.Instance.GetObstacle();

                if (obj != null && !spawnedObjects.Contains(obj))
                {
                    obj.transform.position = point.position;
                    obj.SetActive(true);
                    spawnedObjects.Add(obj);
                }
            }
        }

        foreach (var point in collectiblePoints)
        {
            if (Random.value < 0.7f)
            {
                var obj = PoolManager.Instance.GetCollectible();

                if (obj != null && !spawnedObjects.Contains(obj))
                {
                    obj.transform.position = point.position;
                    obj.SetActive(true);
                    spawnedObjects.Add(obj);
                }
            }
        }
    }

    void OnDisable()
    {
        foreach (var obj in spawnedObjects)
        {
            if (obj != null && obj.gameObject != null)
            {
                obj.SetActive(false);
            }
        }

        spawnedObjects.Clear();
        GameManager.OnGameStarted -= SpawnContent;
    }
}
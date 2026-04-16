using System.Collections.Generic;
using UnityEngine;

public class TileManager : MonoBehaviour
{
    public static TileManager Instance;

    [Header("Tile Settings")]
    public GameObject tilePrefab;
    public int poolSize = 5;

    private Queue<GameObject> tilePool = new Queue<GameObject>();

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // Create pool
        for (int i = 0; i < poolSize; i++)
        {
            GameObject tile = Instantiate(tilePrefab);
            tile.SetActive(false);
            tilePool.Enqueue(tile);
        }
    }

    // ?? NEW: Spawn using position + rotation
    public void SpawnTile(Transform spawnPoint)
    {
        GameObject tile = GetTileFromPool();

        if (tile == null) return;

        tile.transform.position = spawnPoint.position;
        tile.transform.rotation = spawnPoint.rotation;

        tile.SetActive(true);
    }

    GameObject GetTileFromPool()
    {
        if (tilePool.Count > 0)
        {
            GameObject tile = tilePool.Dequeue();
            tilePool.Enqueue(tile);
            return tile;
        }

        return null;
    }

    public void ReturnTile(GameObject tile)
    {
        tile.SetActive(false);
    }
}
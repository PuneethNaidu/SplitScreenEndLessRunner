using UnityEngine;
using System.Collections;

public class TileTrigger : MonoBehaviour
{
    public Transform spawnPoint; // assign in inspector
    public GameObject ParentTile;
    private bool hasSpawned = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!hasSpawned && other.CompareTag("Player"))
        {
            hasSpawned = true;

            TileManager.Instance.SpawnTile(spawnPoint);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            hasSpawned = false;
            StartCoroutine(DisableTile());
        }
    }

    IEnumerator DisableTile()
    {
        yield return new WaitForSeconds(0.2f);
        TileManager.Instance.ReturnTile(ParentTile);
    }

    private void OnEnable()
    {
        hasSpawned = false;
    }
}
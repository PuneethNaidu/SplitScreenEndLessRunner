using UnityEngine;

public class CollectableAndObstacles : MonoBehaviour
{
    public enum ItemType
    {
        Collectible,
        Obstacle
    }

    [SerializeField] private ItemType itemType;
    [SerializeField] private int scoreValue = 10;

    public ItemType Type => itemType;
    public int ScoreValue => scoreValue;

    public void Collect()
    {
        gameObject.SetActive(false);
    }
}
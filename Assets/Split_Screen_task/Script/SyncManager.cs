using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public struct PlayerState
{
    public Vector3 position;
    public Vector3 velocity;
    public float timeStamp;
    public bool collected;
    public bool died;

    public PlayerState(Vector3 pos, Vector3 vel, float time, bool collect, bool death)
    {
        position = pos;
        velocity = vel;
        timeStamp = time;
        collected = collect;
        died = death;
    }
}
public class SyncManager : MonoBehaviour
{
    public static SyncManager Instance;

    public Queue<PlayerState> stateBuffer = new Queue<PlayerState>();
    public float delay = 0.2f; // simulate lag

    private void Awake()
    {
        Instance = this;
    }
    void OnEnable()
    {
        GameManager.OnGameStarted += ResetSync;
    }

    void OnDisable()
    {
        GameManager.OnGameStarted -= ResetSync;
    }
    void ResetSync()
    {
        stateBuffer.Clear();
    }

    public void SendState(Vector3 pos, Vector3 vel, bool collected = false, bool died = false)
    {
        stateBuffer.Enqueue(new PlayerState(pos, vel, Time.time, collected, died));
    }

    public PlayerState? GetState()
    {
        if (stateBuffer.Count == 0) return null;

        PlayerState state = stateBuffer.Peek();

        if (Time.time - state.timeStamp >= delay)
        {
            return stateBuffer.Dequeue();
        }

        return null;
    }
}
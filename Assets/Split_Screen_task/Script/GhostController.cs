using UnityEngine;
using System.Collections;

public class GhostController : MonoBehaviour
{
    public float smoothSpeed = 10f;
    public float velocityInfluence = 0.02f;

    [Header("Effects")]
    [SerializeField] private Material ghostPlayerMaterial;

    [SerializeField] private ParticleSystem collectEffect;
    private Vector3 velocity;
    private bool gameStarted;

    private void Awake()
    {
        ghostPlayerMaterial = GetComponent<MeshRenderer>().material;
        ghostPlayerMaterial.SetFloat("_DissolveAmount", 0);
    }
    void OnEnable()
    {
        GameManager.OnGameStarted += HandleGameStart;
    }
    void OnDisable()
    {
        GameManager.OnGameStarted -= HandleGameStart;
    }
    void HandleGameStart()
    {
        gameStarted = true;
    }
    void Update()
    {
        if (!gameStarted || (GameManager.Instance != null && GameManager.Instance.isGameOver))
            return;
        if (SyncManager.Instance == null) return;
        var state = SyncManager.Instance.GetState();
        if (!state.HasValue) return;
        var data = state.Value;
        velocity = data.velocity;
        transform.position = Vector3.Lerp(
            transform.position,
            data.position,
            smoothSpeed * Time.deltaTime
        ) + velocity * velocityInfluence;

        if (data.collected)
        {
            if (collectEffect != null)
            {
                collectEffect.Play();
            }
        }
        if (data.died)
        {
            TriggerDissolve();
        }
    }
    public void TriggerDissolve()
    {
        StartCoroutine(DissolveRoutine());
    }

    IEnumerator DissolveRoutine()
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime;
            ghostPlayerMaterial.SetFloat("_DissolveAmount", t);
            yield return null;
        }
    }
}
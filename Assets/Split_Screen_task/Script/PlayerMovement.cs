using UnityEngine;
using System.Collections;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using TMPro;

public class PlayerMovement : MonoBehaviour
{

    [Header("Player Data")]
    [SerializeField] private float initial_Speed = 4f;
    [SerializeField] private float Max_Speed = 30f;
    [SerializeField] private float speedRate = 0.2f;
    [SerializeField] private float jumpHeight = 1.0f;
    [SerializeField] private float gravityValue = -9.81f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private ParticleSystem collectEffect;

    [Header("Effects")]
    [SerializeField] private Material playerMaterial;

    [Header("Post Processing")]
    public Volume volume;

    private MotionBlur motionBlur;

    private CharacterController controller;
    private Vector3 playerVelocity;
    private bool jumpRequest;
    private bool gameStarted;
    private float jumpCooldown = 0.2f;
    private float jumpTimer;

    private float currentSpeed;
    private float speedTimer;
    private float gravity;

    private Vector3 lastPosition;
    private Vector3 currentVelocity;

    private void Awake()
    {
        playerMaterial = GetComponent<MeshRenderer>().material;
        controller = GetComponent<CharacterController>();
        if (playerMaterial != null)
            playerMaterial.SetFloat("_DissolveAmount", 0f);
        if (volume != null)
        {
            volume.profile.TryGet(out motionBlur);
        }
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
    void Start()
    {
        currentSpeed = initial_Speed;
        gravity = gravityValue;

    }
    void Update()
    {
        if (!gameStarted || (GameManager.Instance != null && GameManager.Instance.isGameOver))
            return;
        // SPEED INCREASE OVER TIME
        currentSpeed += speedRate * Time.deltaTime;
        currentSpeed = Mathf.Clamp(currentSpeed, initial_Speed, Max_Speed);

        float speed01 = Mathf.InverseLerp(initial_Speed, Max_Speed, currentSpeed);
        GameManager.Instance.UpdateSpeed(currentSpeed);//Update current speed to GameManager to show in UI

        // MOVEMENT (FORWARD RUNNER)
        controller.Move(transform.forward * currentSpeed * Time.deltaTime);

        // JUMP INPUT
        jumpTimer += Time.deltaTime;

        if (jumpTimer > jumpCooldown)
        {
            if (Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
            {
                jumpRequest = true;
                jumpTimer = 0;
            }
        }
        if (jumpRequest && IsGrounded())
        {
            playerVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravityValue);
            jumpRequest = false;
        }
        
        // GRAVITY
        if (IsGrounded() && playerVelocity.y < 0)
            playerVelocity.y = -2f;

        playerVelocity.y += gravity * Time.deltaTime;
        controller.Move(playerVelocity * Time.deltaTime);

        // VELOCITY CALC FOR SYNC
        currentVelocity = (transform.position - lastPosition) / Time.deltaTime;
        lastPosition = transform.position;

        if (SyncManager.Instance != null)
        {
            SyncManager.Instance.SendState(transform.position, currentVelocity);
        }

        // SCORE (distance based)
        GameManager.Instance.AddScore(currentSpeed * Time.deltaTime * 0.1f);

        // MOTION BLUR CONTROL
        if (motionBlur != null)
        {
            motionBlur.intensity.value = Mathf.Lerp(
                0.1f,
                0.6f,
                speed01
            );
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        var item = hit.gameObject.GetComponent<CollectableAndObstacles>();

        if (item == null) return;

        if (item.Type == CollectableAndObstacles.ItemType.Obstacle)
        {
            TriggerDissolve();
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        var item = other.GetComponent<CollectableAndObstacles>();

        if (item == null) return;

        if (item.Type == CollectableAndObstacles.ItemType.Collectible)
        {
            if (collectEffect != null)
            {
                collectEffect.Play();
            }
            GameManager.Instance.AddScore(item.ScoreValue);
            item.Collect();
            SyncManager.Instance.SendState(transform.position, currentVelocity, true, false);
        }
    }
    private bool IsGrounded(float distance = 0.2f)
    {
        Vector3 raycastOriginFirst = transform.position;
        raycastOriginFirst.y -= controller.height / 2f;
        raycastOriginFirst.y += 0.1f;

        Vector3 raycastOriginSecond = raycastOriginFirst;
        raycastOriginFirst -= transform.forward * 0.2f;
        raycastOriginSecond += transform.forward * 0.2f;

        if (Physics.Raycast(raycastOriginFirst, Vector3.down, out RaycastHit hit, distance, groundLayer) || Physics.Raycast(raycastOriginSecond, Vector3.down, out RaycastHit hit2, distance, groundLayer))
        {
            return true;
        }
        return false;
    }

    public void TriggerDissolve()
    {
        StartCoroutine(DissolveRoutine());
    }

    IEnumerator DissolveRoutine()
    {
        SyncManager.Instance.SendState(transform.position, currentVelocity, false, true);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime;
            playerMaterial.SetFloat("_DissolveAmount", t);
            yield return null;
        }
        GameManager.Instance.GameOver();
    }
}

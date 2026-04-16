using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float forwardSpeed = 5f;
    public float jumpForce = 8f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundLayer;

    [Header("Gravity Settings")]
    public float fallMultiplier = 2f;   // stronger gravity when falling
    public float groundStickForce = -2f; // prevents jitter on landing

    

    
    private Rigidbody rb;
    private bool isGrounded;
    private bool jumpRequest;

    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Ground check using raycast
        isGrounded = Physics.Raycast(
            groundCheck.position,
            Vector3.down,
            groundDistance,
            groundLayer
        );

        // Input (Space key)
        if (Input.GetKeyDown(KeyCode.Space))
        {
            jumpRequest = true;
        }

        // Send data for ghost sync
        if (SyncManager.Instance != null)
        {
            SyncManager.Instance.SendState(transform.position, rb.velocity);
        }
    }

    void FixedUpdate()
    {
        // ?? LOCK X AXIS
        rb.velocity = new Vector3(0f, rb.velocity.y, forwardSpeed);

        // Better falling
        if (rb.velocity.y < 0)
        {
            rb.velocity += Vector3.up * Physics.gravity.y * fallMultiplier * Time.fixedDeltaTime;
        }

        // Stick to ground
        if (isGrounded && rb.velocity.y < 0)
        {
            rb.velocity = new Vector3(0f, groundStickForce, forwardSpeed);
        }

        // Jump
        if (jumpRequest && isGrounded)
        {
            rb.velocity = new Vector3(0f, jumpForce, forwardSpeed);
            jumpRequest = false;
        }
    }

    // ?? Gizmos for debugging ground check
    void OnDrawGizmos()
    {
        if (groundCheck == null) return;

        bool grounded = Physics.Raycast(
            groundCheck.position,
            Vector3.down,
            groundDistance,
            groundLayer
        );

        Gizmos.color = grounded ? Color.green : Color.red;

        Gizmos.DrawLine(
            groundCheck.position,
            groundCheck.position + Vector3.down * groundDistance
        );

        Gizmos.DrawWireSphere(
            groundCheck.position + Vector3.down * groundDistance,
            0.05f
        );
    }
}
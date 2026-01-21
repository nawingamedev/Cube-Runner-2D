using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float runSpeed = 5f;
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float slideDuration = 0.5f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb;
    private bool isGrounded;
    private bool isSliding;
    private float currentSpeed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        currentSpeed = runSpeed;
    }

    private void FixedUpdate()
    {
        // Auto-run
        rb.linearVelocity = new Vector2(currentSpeed, rb.linearVelocity.y);
    }

    private void Update()
    {
        CheckGround();
    }

    private void CheckGround()
    {
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundRadius,
            groundLayer
        );
    }

    // ---------- INPUT ACTIONS ----------

    public void Jump()
    {
        if (!isGrounded || isSliding) return;

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    public void Slide()
    {
        if (!isGrounded || isSliding) return;
        StartCoroutine(SlideRoutine());
    }

    private IEnumerator SlideRoutine()
    {
        isSliding = true;
        // TODO: Change collider size here
        yield return new WaitForSeconds(slideDuration);
        // TODO: Reset collider
        isSliding = false;
    }

    // ---------- SPEED CONTROL ----------

    public void SetSpeedMultiplier(float multiplier)
    {
        currentSpeed = runSpeed * multiplier;
    }

    public void ResetSpeed()
    {
        currentSpeed = runSpeed;
    }
}

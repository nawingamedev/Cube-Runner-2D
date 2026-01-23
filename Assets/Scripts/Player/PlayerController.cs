using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float runSpeed = 5f;
    [SerializeField] private float boostSpeed = 5f;
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float slideDuration = 3f;
    [SerializeField] private float boostDuration = 10;

    [Header("VisualObjects")]
    [SerializeField] private Transform character;
    [SerializeField] private Vector2 colloiderNormalOffset,colloiderNormalSize;
    [SerializeField] private Vector2 colloiderSlideOffset,colloiderSlideSize;
    [SerializeField] private Vector2 characterNormalScale,characterSlideScale;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    public bool isPaused;

    private Rigidbody2D rb;
    private BoxCollider2D boxCollider;
    private bool isGrounded;
    private bool isSliding;
    private bool isSpeedBoost;
    private bool isImmune;
    private float currentSpeed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
        currentSpeed = runSpeed;
    }

    private void FixedUpdate()
    {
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
    public void SpeedBoost()
    {
        if (!isSpeedBoost)
        {
            StartCoroutine(SpeedBoostRoutine());
        }
    }
    private IEnumerator SpeedBoostRoutine()
    {
        isSpeedBoost = true;
        currentSpeed = boostSpeed;
        yield return new WaitForSeconds(boostDuration);
        currentSpeed = runSpeed;
        isSpeedBoost = false;
    }

    private IEnumerator SlideRoutine()
    {
        isSliding = true;
        float elapse = 0;
        float t;
        while(elapse < 0.5f)
        {
            t = elapse/0.5f;
            character.localScale = Vector2.Lerp(characterNormalScale,characterSlideScale,t);
            boxCollider.size = Vector2.Lerp(colloiderNormalSize,colloiderSlideSize,t);
            boxCollider.offset = Vector2.Lerp(colloiderNormalOffset,colloiderSlideOffset,t);
            elapse += Time.deltaTime;
            yield return null;
        }
        yield return new WaitForSeconds(slideDuration);
        elapse = 0;
        while(elapse < 0.5f)
        {
            t = elapse/0.5f;
            character.localScale = Vector2.Lerp(characterSlideScale,characterNormalScale,t);
            boxCollider.size = Vector2.Lerp(colloiderSlideSize,colloiderNormalSize,t);
            boxCollider.offset = Vector2.Lerp(colloiderSlideOffset,colloiderNormalOffset,t);
            elapse += Time.deltaTime;
            yield return null;
        }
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

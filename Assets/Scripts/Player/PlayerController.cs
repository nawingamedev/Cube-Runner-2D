using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float runSpeed = 5f;
    [SerializeField] private float boostSpeed = 5f;
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float fallBackTime = 0.5f;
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

    public delegate void PlayerDead(int dist,int coin);
    public static PlayerDead playerDead;
    public delegate void DistanceTraveled(int dist);
    public static DistanceTraveled distanceTraveled;
    public delegate void CoinCollected(int coin);
    public static CoinCollected coinCollected;
    private Rigidbody2D rb;
    private BoxCollider2D boxCollider;
    private bool isGrounded;
    private bool isSliding;
    private bool isSpeedBoost;
    private bool isImmune;
    private bool isStart;
    private float currentSpeed;
    private float startXPos;
    private float lastPosX;
    private int coinCount;
    private float distance;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
        currentSpeed = runSpeed;
        isStart = true;
        isImmune = false;
        startXPos = transform.position.x;
    }

    private void FixedUpdate()
    {
        if(isStart){
            float dist = Mathf.Abs(lastPosX - transform.position.x);
            lastPosX = transform.position.x;
            if (dist < 0.1f)
            {
                rb.linearVelocity = new Vector2(currentSpeed, rb.linearVelocity.y);
                isStart = false;
                Invoke(nameof(DelayStart),1.0f);
            }
            else{
                rb.linearVelocity = new Vector2(currentSpeed, rb.linearVelocity.y);
            }
        }
    }

    private void Update()
    {
        CheckGround();
        distance = Mathf.Abs(startXPos - transform.position.x);
        distanceTraveled?.Invoke(Mathf.RoundToInt(distance));
    }
    private void OnEnable()
    {
        PlayingState.jump += Jump;
        PlayingState.slide += Slide;
        PlayingState.speedBoost += SpeedBoost;
    }
    private void OnDisable()
    {
        PlayingState.jump -= Jump;
        PlayingState.slide -= Slide;
        PlayingState.speedBoost -= SpeedBoost;
    }
    private void CheckGround()
    {
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundRadius,
            groundLayer
        );
    }
    private void DelayStart()
    {
        isStart = true;
    }

    // ---------- INPUT ACTIONS ----------

    void Jump()
    {
        if (!isGrounded || isSliding) return;

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    void Slide()
    {
        if (!isGrounded || isSliding) return;
        StartCoroutine(SlideRoutine());
    }
    void SpeedBoost()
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
    // ---------- GAME OVER ----------
    public void Gameover(ObstacleType obstacle)
    {
        if (obstacle == ObstacleType.spikes)
        {
            if (isImmune)
            {
                return;
            }
            isStart = false;
            playerDead?.Invoke(Mathf.RoundToInt(distance),coinCount);
        }
        else if(obstacle == ObstacleType.pitfall)
        {
            isStart = false;
            playerDead?.Invoke(Mathf.RoundToInt(distance),coinCount);
        }
    }
    public void CoinCollect(int coin)
    {
        coinCount += coin;
        coinCollected?.Invoke(coinCount);
    }
}

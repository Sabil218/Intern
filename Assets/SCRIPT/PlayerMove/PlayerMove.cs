using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMove : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 8f;
    public string groundLayerName = "Ground";
    public bool canMove = true;

    [HideInInspector] public Animator animator;
    [HideInInspector] public Rigidbody2D rb;

    private SpriteRenderer sr;
    private bool isGrounded;

    [Header("Move Smoothing")]
    public float acceleration;
    public float deceleration;

    private float targetSpeed;
    private float currentSpeed;

    [HideInInspector] public bool isInFreeMoveZone = false;

    [Header("Free Move Settings")]
    public float freeMoveSpeed = 4f;
    public float freeMoveAcceleration = 10f;
    public float freeMoveDeceleration = 10f;

    private bool isAtLadderTop = false;

    [HideInInspector] public bool blockW = false;

    private bool blockJumpForOneFrame = false;
    private bool blockClimbInput = false;

    [HideInInspector] public bool isAutoMoving = false;

    [Header("Dust Effect")]
    public Vector2 dustOffset = new Vector2(1.84f, 0f);
    public ParticleSystem FreeMoveDust;

    [Header("Climbing Settings")]
    public float climbSpeed = 4f;
    public Transform ladderCheck;
    public float ladderCheckRadius = 0.2f;
    public LayerMask ladderLayer;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.1f;

    private float verticalInput = 0f;
    private bool isClimbing = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (isAutoMoving)
        {
            animator.SetFloat("isWalking", Mathf.Abs(rb.linearVelocity.x));
        }

        if (!canMove) return;

        verticalInput = Input.GetAxisRaw("Vertical");

        if (blockJumpForOneFrame)
        {
            blockJumpForOneFrame = false;
            return;
        }

        // ====================================================
        // FREE MOVE
        // ====================================================
        if (isInFreeMoveZone)
        {
            rb.gravityScale = 0;

            float moveX = 0f;
            float moveY = 0f;

            if (Input.GetKey(KeyCode.D)) moveX = 1f;
            else if (Input.GetKey(KeyCode.A)) moveX = -1f;

            if (Input.GetKey(KeyCode.W)) moveY = 1f;
            else if (Input.GetKey(KeyCode.S)) moveY = -1f;

            Vector2 targetVel = new Vector2(moveX, moveY) * freeMoveSpeed;

            Vector2 newVel = new Vector2(
                Mathf.MoveTowards(rb.linearVelocity.x, targetVel.x, freeMoveAcceleration * Time.deltaTime),
                Mathf.MoveTowards(rb.linearVelocity.y, targetVel.y, freeMoveAcceleration * Time.deltaTime)
            );

            rb.linearVelocity = newVel;

            float speedPercent = newVel.magnitude / freeMoveSpeed;
            animator.SetFloat("isWalking", speedPercent);

            // ===== FIX ARAH =====
            if (moveX > 0.1f)
                sr.flipX = false;
            else if (moveX < -0.1f)
                sr.flipX = true;

            return;
        }

        // ====================================================
        // NORMAL MOVE
        // ====================================================
        rb.gravityScale = isClimbing ? 0 : 1;

        float moveInput = 0f;

        if (Input.GetKey(KeyCode.D)) moveInput = 1f;
        else if (Input.GetKey(KeyCode.A)) moveInput = -1f;

        targetSpeed = moveInput * moveSpeed;

        currentSpeed = Mathf.MoveTowards(
            currentSpeed,
            targetSpeed,
            (Mathf.Abs(targetSpeed) > 0.01f ? acceleration : deceleration) * Time.deltaTime
        );

        rb.linearVelocity = new Vector2(currentSpeed, rb.linearVelocity.y);

        // ===== FIX ARAH =====
        if (currentSpeed > 0.1f)
            sr.flipX = false;
        else if (currentSpeed < -0.1f)
            sr.flipX = true;

        // Stop overwrite saat climbing
        if (isClimbing) return;

        animator.SetFloat("isWalking", Mathf.Abs(currentSpeed));

        // Jump
        if (!isInFreeMoveZone && !isClimbing && !isAtLadderTop)
        {
            if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                isGrounded = false;
            }
        }

        if (blockW)
        {
            if (verticalInput > 0f)
            {
                verticalInput = 0f;
            }
        }
    }

    void FixedUpdate()
    {
        bool touchingLadder = Physics2D.OverlapCircle(
            ladderCheck.position,
            ladderCheckRadius,
            ladderLayer
        );

        bool grounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            LayerMask.GetMask(groundLayerName)
        );

        isClimbing = touchingLadder;

        if (isInFreeMoveZone)
        {
            rb.gravityScale = 0;
            return;
        }

        // ====================================================
        // STOP CLIMBING DI ATAS
        // ====================================================
        if (isAtLadderTop)
        {
            isClimbing = false;

            rb.gravityScale = 1f;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);

            blockClimbInput = true;
            verticalInput = 0f;

            return;
        }

        // ====================================================
        // CLIMBING
        // ====================================================
        if (isClimbing)
        {
            rb.gravityScale = 0f;

            float newY = verticalInput * climbSpeed;

            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                newY
            );

            animator.SetFloat("isWalking", Mathf.Abs(verticalInput));

            if (Mathf.Abs(verticalInput) < 0.1f)
            {
                animator.SetFloat("isWalking", Mathf.Abs(rb.linearVelocity.x));
            }

            float moveX = Input.GetAxisRaw("Horizontal");

            // ===== FIX ARAH =====
            if (moveX > 0.1f)
                sr.flipX = false;
            else if (moveX < -0.1f)
                sr.flipX = true;

            return;
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer(groundLayerName))
        {
            isGrounded = true;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer(groundLayerName))
        {
            isGrounded = false;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("LadderTop"))
        {
            isAtLadderTop = true;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("LadderTop"))
        {
            isAtLadderTop = false;
        }
    }

    // ====================================================
    // FREEZE PLAYER
    // ====================================================
    public void FreezePlayer()
    {
        canMove = false;

        rb.linearVelocity = Vector2.zero;

        animator.speed = 0f;
        animator.enabled = false;
    }

    public void UnfreezePlayer()
    {
        canMove = true;

        animator.enabled = true;
        animator.speed = 1f;
    }

    // ====================================================
    // FADE PLAYER
    // ====================================================
    public void Fade(float startAlpha, float endAlpha, float duration)
    {
        StartCoroutine(FadeRoutine(startAlpha, endAlpha, duration));
    }

    IEnumerator FadeRoutine(float startA, float endA, float time)
    {
        float t = 0;

        Color c = sr.color;

        while (t < time)
        {
            t += Time.deltaTime;

            float a = Mathf.Lerp(startA, endA, t / time);

            sr.color = new Color(c.r, c.g, c.b, a);

            yield return null;
        }

        sr.color = new Color(c.r, c.g, c.b, endA);
    }

    // ====================================================
    // FREE MOVE DUST EFFECT
    // ====================================================
    public void PlayFreeMoveDust()
    {
        if (!isInFreeMoveZone) return;
        if (FreeMoveDust == null) return;

        Transform dust = FreeMoveDust.transform;

        if (sr.flipX)
            dust.localPosition = new Vector3(dustOffset.x, dustOffset.y, 0);
        else
            dust.localPosition = new Vector3(-dustOffset.x, dustOffset.y, 0);

        FreeMoveDust.Play();
    }
}
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovePointClick : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 8f;
    public string groundLayerName = "Ground";
    public bool canMove = true;
    private Animator animator;

    private Rigidbody2D rb;
    private bool isGrounded;
    private SpriteRenderer sr;

    [Header("Move Smoothing")]
    public float acceleration = 30f;
    public float deceleration = 40f;

    private float targetSpeed;
    private float currentSpeed;

    [HideInInspector] public bool isInFreeMoveZone = false;

    [Header("Free Move Settings")]
    public float freeMoveSpeed = 4f;
    public float freeMoveAcceleration = 10f;
    public float freeMoveDeceleration = 10f;

    [HideInInspector] public bool hasTarget = false;
    [HideInInspector] public Vector2 targetPos;
    [HideInInspector] public bool targetIsFreeMove = false;

    private bool blockJumpForOneFrame = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        float speedPercent = 0f;

        

        if (blockJumpForOneFrame)
        {
            blockJumpForOneFrame = false;
            return;
        }

        // 🔹 Free move (ladder)
        if (isInFreeMoveZone || targetIsFreeMove)
        {
            Vector2 dir = (targetPos - (Vector2)transform.position);
            float dist = dir.magnitude;

            if (dist < 0.15f)
            {
                rb.linearVelocity = Vector2.zero;
                hasTarget = false;
                targetIsFreeMove = false;

                // 🔹 Anggap grounded biar animasi bisa idle
                isGrounded = true;

                // 🔹 Stop animasi
                animator.SetFloat("isWalking", 0f); // perhatikan huruf kecil, kamu salah ketik “IsWalking” di atas
                animator.speed = 1f;

                return;
            }

            else
            {
                dir.Normalize();
                Vector2 desired = dir * freeMoveSpeed;
                Vector2 newVel = Vector2.zero;

                newVel.x = Mathf.MoveTowards(rb.linearVelocity.x, desired.x, freeMoveAcceleration * Time.deltaTime);
                newVel.y = Mathf.MoveTowards(rb.linearVelocity.y, desired.y, freeMoveAcceleration * Time.deltaTime);

                rb.gravityScale = 0f;
                rb.linearVelocity = newVel;

                speedPercent = rb.linearVelocity.magnitude / freeMoveSpeed;
                animator.speed = Mathf.Lerp(0.3f, 1f, speedPercent);
                animator.SetFloat("isWalking", speedPercent);

                if (rb.linearVelocity.x > 0.1f) sr.flipX = true;
                else if (rb.linearVelocity.x < -0.1f) sr.flipX = false;
            }

            return;
        }
        else
        {
            rb.gravityScale = 1f;
        }

        // 🔹 Point & Click movement (horizontal)
        float moveInput = 0f;

        if (hasTarget)
        {
            float deltaX = targetPos.x - transform.position.x;
            if (Mathf.Abs(deltaX) < 0.1f)
            {
                hasTarget = false;
                targetIsFreeMove = false;
                moveInput = 0f;

                //stop animasi walking
                animator.SetFloat("isWalking", 0f);
                animator.speed = 1f;
            }
            else
            {
                moveInput = Mathf.Sign(deltaX);
            }
        }

        targetSpeed = moveInput * moveSpeed;
        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed,
            (Mathf.Abs(targetSpeed) > 0.01f ? acceleration : deceleration) * Time.deltaTime);

        rb.linearVelocity = new Vector2(currentSpeed, rb.linearVelocity.y);

        speedPercent = Mathf.Abs(currentSpeed) / moveSpeed;
        animator.speed = Mathf.Lerp(0.3f, 1f, speedPercent);
        animator.SetFloat("isWalking", Mathf.Abs(currentSpeed));

        if (currentSpeed > 0.1f) sr.flipX = true;
        else if (currentSpeed < -0.1f) sr.flipX = false;

        if (hasTarget)
        {
            float dy = targetPos.y - transform.position.y;
            if (dy > 0.5f && isGrounded)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                isGrounded = false;
            }
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer(groundLayerName))
            isGrounded = true;
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer(groundLayerName))
            isGrounded = false;
    }

    public void SetMoveTarget(Vector2 worldPos, bool isFreeMove)
    {
        targetPos = worldPos;
        hasTarget = true;
        targetIsFreeMove = isFreeMove;
        if (isFreeMove)
        {
            rb.linearVelocity = Vector2.zero;
            rb.gravityScale = 0f;
        }
    }

    public void ClearTarget()
    {
        hasTarget = false;
        targetIsFreeMove = false;
    }
}

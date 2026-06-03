using UnityEngine;

public class CrabAI : MonoBehaviour
{
    [Header("References")]
    public Collider2D playerCollider;
    public Transform targetHole;
    public Animator animator;

    [Header("Movement Speed")]
    public float wanderSpeed = 1.5f;
    public float scaredSpeed = 3f;

    [Header("Acceleration")]
    public float speedSmooth = 5f;

    [Header("Detection")]
    public float detectDistance = 3f;
    public float repulsionForce = 3f;

    [Header("Hole")]
    public float moveToHoleSpeed = 2f;
    public float holeDetectDistance = 1.5f;

    [Header("Wander")]
    public float changeDirTime = 2f;

    [Header("Wander Area")]
    public Collider2D wanderArea;

    private bool goToHole = false;
    private bool isEntering = false;

    private Vector2 wanderDirection;
    private float dirTimer;

    private Rigidbody2D rb;

    public bool scared = false;

    // smooth speed
    private float currentSpeed;
    private float targetSpeed;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        rb.gravityScale = 0;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        currentSpeed = wanderSpeed;
        targetSpeed = wanderSpeed;

        PickRandomDirection();
    }

    void Update()
    {
        if (goToHole)
        {
            MoveToHole();
            return;
        }

        // smooth perubahan speed
        currentSpeed = Mathf.Lerp(
            currentSpeed,
            targetSpeed,
            speedSmooth * Time.deltaTime
        );

        Wander();
        RepelFromPlayer();
    }

    // =====================================
    // RANDOM WANDER
    // =====================================
    void Wander()
    {
        dirTimer -= Time.deltaTime;

        // ganti arah random
        if (dirTimer <= 0)
        {
            PickRandomDirection();
        }

        // kalau keluar area → balik tengah
        if (!IsInsideArea())
        {
            Vector2 center = wanderArea.bounds.center;

            wanderDirection =
                ((Vector2)center - rb.position).normalized;

            dirTimer = changeDirTime;
        }

        rb.MovePosition(
            rb.position +
            wanderDirection * currentSpeed * Time.deltaTime
        );
    }

    bool IsInsideArea()
    {
        return wanderArea.OverlapPoint(transform.position);
    }

    void PickRandomDirection()
    {
        wanderDirection = Random.insideUnitCircle.normalized;

        // cegah vector terlalu kecil
        if (wanderDirection.magnitude < 0.2f)
        {
            wanderDirection = Vector2.right;
        }

        dirTimer = changeDirTime;
    }

    // =====================================
    // PLAYER REPULSION
    // =====================================
    void RepelFromPlayer()
    {
        if (playerCollider == null)
            return;

        Vector2 closestPoint =
            playerCollider.ClosestPoint(transform.position);

        float dist =
            Vector2.Distance(transform.position, closestPoint);

        // player dekat
        if (dist < detectDistance)
        {
            scared = true;

            // speed naik perlahan
            targetSpeed = scaredSpeed;

            Vector2 dir =
                ((Vector2)transform.position - closestPoint).normalized;

            rb.MovePosition(
                rb.position +
                dir * repulsionForce * Time.deltaTime
            );
        }
        else
        {
            // balik normal perlahan
            targetSpeed = wanderSpeed;
        }
    }

    // =====================================
    // MOVE TO HOLE
    // =====================================
    void MoveToHole()
    {
        if (isEntering)
            return;

        Vector2 newPos = Vector2.MoveTowards(
            transform.position,
            targetHole.position,
            moveToHoleSpeed * Time.deltaTime
        );

        rb.MovePosition(newPos);

        if (Vector2.Distance(transform.position, targetHole.position) < 0.05f)
        {
            StartEntering();
        }
    }

    void StartEntering()
    {
        Debug.Log("MASUK ANIM ENTER HOLE!!!");

        isEntering = true;

        animator.SetTrigger("EnterHole");
    }

    public void OnEnterHoleFinished()
    {
        CrabManager.Instance.CrabEntered();
    }

    // =====================================
    // PLAYER HARUS GIRING CRAB KE HOLE
    // =====================================
    public void TriggerGoToHole(Transform target)
    {
        // harus scared dulu
        if (!scared)
            return;

        // crab harus dekat hole
        float dist = Vector2.Distance(
            transform.position,
            target.position
        );

        if (dist > holeDetectDistance)
            return;

        goToHole = true;
        targetHole = target;
    }

    // =====================================
    // WALL BOUNCE
    // =====================================
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // ignore player
        if (!collision.collider.CompareTag("Player"))
        {
            Vector2 normal = collision.contacts[0].normal;

            wanderDirection =
                Vector2.Reflect(wanderDirection, normal).normalized;

            dirTimer = changeDirTime;
        }
    }
}
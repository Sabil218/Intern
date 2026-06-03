using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;


public class PuzzleAnginController : MonoBehaviour
{
    [Header("Leaves")]
    public Rigidbody2D[] leaves;
    private bool[] leafMoving;
    public int maxLeavesPerSwipe = 2;

    [Header("Wind Areas (Collider Only)")]
    public Collider2D windAreaA;
    public Collider2D windAreaB;

    [Header("Swipe Settings")]
    public float minSwipeDistance = 30f;
    public float moveStep = 0.6f;
    private bool canSwipeWind;

    [Header("Movement Feel")]
    public float moveDuration = 0.25f;
    public float pushForce = 0.15f;

    [Header("Post Slide Damping")]
    public float afterSlideVelocity = 0.4f;
    public float dampingTime = 0.4f;

    private Vector2 startPos;
    private bool puzzleCompleted;

    [Header("Completion")]
    public float clearThreshold = 0.8f;
    private int totalLeaves;
    private int clearedLeaves;
    private Collider2D[] leafColliders;

    [Header("UI")]
    public GameObject pressESign;

    [Header("Move Settings")]
    public Transform moveTarget;
    public float moveSpeed = 3f;
    public float stopDistance = 0.1f;
    private bool inRange;
    private bool isAutoMoving;
    private PlayerMove player;
    [Header("Cameras")]
    public CinemachineVirtualCamera mainVcam;
    public CinemachineVirtualCamera puzzleVcam;

    [Header("Final Photo")]
    public GameObject fotoKeluarga;
    
    private HashSet<Rigidbody2D> clearedLeafSet = new HashSet<Rigidbody2D>();
    [Header("Foto Flow")]
    public GameObject fotoKeluargaWorld;
    public GameObject fotoPanel;

    public float worldFadeDuration = 1f;
    public float delayBeforeFade = 0.5f;

    private bool panelOpen;


    void Start()
    {
        canSwipeWind = false;
        pressESign?.SetActive(false);
        fotoKeluarga.SetActive(false);
        totalLeaves = leaves.Length;
        leafMoving = new bool[leaves.Length];

        leafColliders = new Collider2D[leaves.Length];
        for (int i = 0; i < leaves.Length; i++)
            leafColliders[i] = leaves[i].GetComponent<Collider2D>();

        mainVcam.Priority = 10;
        puzzleVcam.Priority = 0;
    }


    void Update()
    {
        // PANEL CLOSE HARUS PALING ATAS
        if (panelOpen && Input.GetKeyDown(KeyCode.E))
        {
            CloseFotoPanel();
            return;
        }

        if (puzzleCompleted) return;

        if (inRange && !isAutoMoving && Input.GetKeyDown(KeyCode.E))
        {
            StartCoroutine(MovePlayerToTarget());
            return;
        }

        if (!isAutoMoving && canSwipeWind)
            HandleSwipe();
    }



    IEnumerator MovePlayerToTarget()
    {
        isAutoMoving = true;
        pressESign.SetActive(false);

        player.canMove = false;
        player.isAutoMoving = true;

        while (Vector2.Distance(player.transform.position, moveTarget.position) > stopDistance)
        {
            Vector2 dir = (moveTarget.position - player.transform.position).normalized;

            player.rb.linearVelocity = dir * moveSpeed;

            player.animator.SetFloat("isWalking", Mathf.Abs(player.rb.linearVelocity.x));

            if (player.rb.linearVelocity.x > 0.1f)
                player.GetComponent<SpriteRenderer>().flipX = true;
            else if (player.rb.linearVelocity.x < -0.1f)
                player.GetComponent<SpriteRenderer>().flipX = false;

            yield return null;
        }

        // berhenti total
        player.rb.linearVelocity = Vector2.zero;
        player.animator.SetFloat("isWalking", 0);
        player.GetComponent<SpriteRenderer>().flipX = true;
        
        canSwipeWind = true;
        player.isAutoMoving = false;
        player.canMove = false;
        mainVcam.Priority = 0;
        puzzleVcam.Priority = 10;
        isAutoMoving = false;
    }



    void HandleSwipe()
    {
        if (Input.GetMouseButtonDown(0))
            startPos = Input.mousePosition;

        if (Input.GetMouseButtonUp(0))
        {
            Vector2 endPos = Input.mousePosition;
            Vector2 swipe = endPos - startPos;

            // kalau swipe lebih vertikal, ABAIKAN
            if (Mathf.Abs(swipe.y) > Mathf.Abs(swipe.x))
                return;

            // hanya kiri / kanan
            Vector2 direction = new Vector2(Mathf.Sign(swipe.x), 0f);

            Vector2 worldPos = Camera.main.ScreenToWorldPoint(startPos);

            Collider2D activeArea = null;

            if (windAreaA != null && windAreaA.OverlapPoint(worldPos))
                activeArea = windAreaA;
            else if (windAreaB != null && windAreaB.OverlapPoint(worldPos))
                activeArea = windAreaB;

            if (activeArea == null) return;

            StartCoroutine(MoveLeavesByArea(activeArea, direction));
        }
    }

    IEnumerator MoveLeavesByArea(Collider2D area, Vector2 direction)
    {
        Vector2 swipeWorldPos = Camera.main.ScreenToWorldPoint(startPos);

        // simpan kandidat daun
        List<int> candidates = new List<int>();

        for (int i = 0; i < leaves.Length; i++)
        {
            if (!leaves[i].simulated || leafMoving[i]) continue;

            Collider2D leafCol = leafColliders[i];
            if (leafCol == null) continue;

            if (!area.bounds.Intersects(leafCol.bounds)) continue;

            candidates.Add(i);
        }

        // urutkan berdasarkan jarak ke swipe
        candidates.Sort((a, b) =>
            Vector2.Distance(leaves[a].position, swipeWorldPos)
            .CompareTo(Vector2.Distance(leaves[b].position, swipeWorldPos))
        );

        // gerakkan hanya N daun terdekat
        int count = Mathf.Min(maxLeavesPerSwipe, candidates.Count);

        for (int i = 0; i < count; i++)
        {
            StartCoroutine(MoveSingleLeaf(candidates[i], direction));
        }

        yield return null;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        inRange = true;
        player = other.GetComponent<PlayerMove>();
        pressESign?.SetActive(true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        inRange = false;
        pressESign?.SetActive(false);
    }




    IEnumerator MoveSingleLeaf(int index, Vector2 direction)
    {
        Collider2D col = leafColliders[index];
        if (col != null) col.enabled = false;


        leafMoving[index] = true;
        Rigidbody2D leaf = leaves[index];

        // STEP 1: dorongan awal
        leaf.linearVelocity = Vector2.zero;
        leaf.AddForce(direction * pushForce, ForceMode2D.Impulse);
        yield return new WaitForSeconds(0.05f);

        // STEP 2: slide halus
        Vector2 start = leaf.position;
        Vector2 target = start + direction * moveStep;

        float t = 0f;
        while (t < moveDuration)
        {
            leaf.MovePosition(Vector2.Lerp(start, target, t / moveDuration));
            t += Time.deltaTime;
            yield return null;
        }

        leaf.MovePosition(target);

        // STEP 3: sisa gerak, lalu melambat
        leaf.linearVelocity = direction * afterSlideVelocity;

        float dampT = 0f;
        Vector2 initialVel = leaf.linearVelocity;
        while (dampT < dampingTime)
        {
            leaf.linearVelocity = Vector2.Lerp(initialVel, Vector2.zero, dampT / dampingTime);
            dampT += Time.deltaTime;
            yield return null;
        }

        // STEP 4: stop total
        leaf.linearVelocity = Vector2.zero;
        leafMoving[index] = false;
        if (col != null) col.enabled = true;

    }

    public void LeafCleared(Rigidbody2D leaf)
    {
        if (clearedLeafSet.Contains(leaf)) return; // sudah dihitung

        clearedLeafSet.Add(leaf);
        clearedLeaves = clearedLeafSet.Count;

        Debug.Log($"Leaf masuk: {clearedLeaves}/{totalLeaves}");

        if (!puzzleCompleted && clearedLeaves >= totalLeaves)
        {
            CompletePuzzle();
        }
    }


    void CompletePuzzle()
    {
        puzzleCompleted = true;
        

        player.canMove = true;
        mainVcam.Priority = 10;
        puzzleVcam.Priority = 0;

        StartCoroutine(FotoSequence());
    }

    IEnumerator FotoSequence()
    {
        // 1. Munculkan foto di world
        fotoKeluargaWorld.SetActive(true);

        SpriteRenderer sr = fotoKeluargaWorld.GetComponent<SpriteRenderer>();
        Color c = sr.color;
        c.a = 1f;
        sr.color = c;

        // 2. Jeda biar kamera settle
        yield return new WaitForSeconds(delayBeforeFade);

        // 3. Fade OUT foto world
        float t = 0f;
        while (t < worldFadeDuration)
        {
            c.a = Mathf.Lerp(1f, 0f, t / worldFadeDuration);
            sr.color = c;
            t += Time.deltaTime;
            yield return null;
        }

        c.a = 0f;
        sr.color = c;

        // 4. Matikan foto world
        fotoKeluargaWorld.SetActive(false);

        // 5. Buka panel
        fotoPanel.SetActive(true);
        panelOpen = true;
    }



    void CloseFotoPanel()
    {
        fotoPanel.SetActive(false);
        panelOpen = false;

        StartCoroutine(FadeInWorldFoto());
    }



    IEnumerator FadeInWorldFoto()
    {
        fotoKeluargaWorld.SetActive(true);

        SpriteRenderer sr = fotoKeluargaWorld.GetComponent<SpriteRenderer>();
        Color c = sr.color;
        c.a = 0f;
        sr.color = c;

        float t = 0f;
        while (t < worldFadeDuration)
        {
            c.a = Mathf.Lerp(0f, 1f, t / worldFadeDuration);
            sr.color = c;
            t += Time.deltaTime;
            yield return null;
        }

        c.a = 1f;
        sr.color = c;
    }





}

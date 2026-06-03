using Cinemachine;
using System.Collections;
using UnityEngine;

public class FireFlyMoveArea : MonoBehaviour
{
    [Header("Move Area")]
    public Transform centerPoint;
    public float radius = 1f;
    public float moveSpeed = 1.5f;

    [Header("Blink")]
    public SpriteRenderer spriteGlow;
    public SpriteRenderer spriteInti;
    public float speedBlink = 2f;
    public float delayBeforeFade = 0.5f;

    private Vector3 localOffset;

    private float timer;
    private bool startBlink;
    private float blinkOffset;

    [Header("Final Target")]
    public Transform finalTarget;
    public float flyToTargetSpeed = 3f;
    public float delayBeforeFly = 1.5f;
    private bool flyToTarget;
    private bool hasArrived;


    [Header("Camera Zoom")]
    public CinemachineVirtualCamera fireflyCam;
    public CinemachineVirtualCamera playerCam;
    private PlayerMove player;
    public System.Action<FireFlyMoveArea> onArrived;
    public GameObject lanternOn;



    private void Awake()
    {
        player = FindObjectOfType<PlayerMove>();
    }
    void Start()
    {
        PickNewTarget();
        StartCoroutine(MoveRoutine());

        timer = 0f;
        startBlink = false;
        blinkOffset = Random.Range(0f, 10f); // ✨ beda tiap firefly

        playerCam.Priority = 10;
        fireflyCam.Priority = 0;
        lanternOn.SetActive(false);
    }

    void Update()
    {
        // tarik AREA random ke target
        if (flyToTarget && !hasArrived && finalTarget != null && centerPoint != null)
        {
            centerPoint.position = Vector3.MoveTowards(
                centerPoint.position,
                finalTarget.position,
                flyToTargetSpeed * Time.deltaTime
            );

            // ✅ CEK SUDAH SAMPAI
            if (Vector3.Distance(centerPoint.position, finalTarget.position) < 0.05f)
            {
                OnArrivedAtFinalTarget();
            }
        }


        if (!startBlink)
        {
            timer += Time.deltaTime;
            if (timer >= delayBeforeFade)
                startBlink = true;
            return;
        }

        float alpha = (Mathf.Sin((Time.time + blinkOffset) * speedBlink) + 1f) * 0.5f;
        SetAlpha(spriteGlow, alpha);
        SetAlpha(spriteInti, alpha);
    }




    void SetAlpha(SpriteRenderer sr, float a)
    {
        if (sr == null) return;
        Color c = sr.color;
        c.a = a;
        sr.color = c;
    }

    void PickNewTarget()
    {
        Vector2 randomCircle = Random.insideUnitCircle * radius;
        localOffset = new Vector3(randomCircle.x, randomCircle.y, 0f);
    }


    IEnumerator MoveRoutine()
    {
        while (true)
        {
            Vector3 worldTarget = centerPoint.position + localOffset;

            while (Vector3.Distance(transform.position, worldTarget) > 0.05f)
            {
                worldTarget = centerPoint.position + localOffset; // 🔥 UPDATE TERUS

                transform.position = Vector3.MoveTowards(
                    transform.position,
                    worldTarget,
                    moveSpeed * Time.deltaTime
                );

                yield return null;
            }

            PickNewTarget();
        }
    }



    public void FlyToTarget(Transform target)
    {
        finalTarget = target;
        fireflyCam.Priority = 10;
        playerCam.Priority = 0;
        player.Fade(1f, 0f, 0.5f);
        player.FreezePlayer();
        player.animator.SetFloat("isWalking", 0);
        StartCoroutine(DelayFlyRoutine());
    }

    IEnumerator DelayFlyRoutine()
    {
        yield return new WaitForSeconds(delayBeforeFly);
        flyToTarget = true;
    }

    void OnArrivedAtFinalTarget()
    {
        hasArrived = true;
        flyToTarget = false;

        fireflyCam.Priority = 0;
        playerCam.Priority = 10;

        player.Fade(0f, 1f, 0.5f);
        player.UnfreezePlayer();
        player.canMove = true;

        // 🔥 LAPOR KE MANAGER
        onArrived?.Invoke(this);
        lanternOn.SetActive(true);

    }


}

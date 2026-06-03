using UnityEngine;
using System.Collections;
using Cinemachine;

public class CliffFenceInteract : MonoBehaviour
{
    [Header("UI")]
    public GameObject pressESign;

    [Header("Move Settings")]
    public Transform moveTarget;
    public float moveSpeed = 3f;
    public float stopDistance = 0.1f;



    [Header("Camera")]
    public CinemachineVirtualCamera playerVCam;
    public CinemachineVirtualCamera viewVCam;

    [Header("Camera Durations")]
    public float camSwitchDelay = 0.2f;
    public float viewDuration = 2f;        // ⏱️ lama di camera view
    public float returnDelay = 0.2f;        // ⏱️ delay balik ke player cam

    private bool inRange = false;
    private bool isViewing = false;
    private PlayerMove player;

    [Header("View Settings")]
    public Transform moveOnView;
    public float moveYoffset = 1.8f;
    public float moveDuration = 0.5f; // ⏱️ durasi naik/turun
    public Transform moveDownView;
    public float moveYoffsetDown = 1.8f;


    private Vector3 viewObjectPos;
    private Vector3 viewObjectDownPos;

    [Header("Force Front")]
    public bool forceFrontOnce = true;
    private bool waitForMoveInput = false;
    



    private void Start()
    {
        pressESign?.SetActive(false);

        viewVCam.Priority = 0;
        playerVCam.Priority = 10;

        if (moveOnView != null)
            viewObjectPos = moveOnView.position;

        if (moveDownView != null)
            viewObjectDownPos = moveDownView.position;

    }

    private void Update()
    {
        if (!inRange) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (!isViewing)
                StartCoroutine(EnterViewRoutine());
            else
                StartCoroutine(ReturnCameraToPlayer());
        }

        if (waitForMoveInput)
        {
            if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D))
            {
                player.animator.Rebind();
                player.animator.Update(0f);
                waitForMoveInput = false;
            }
        }
    }

    IEnumerator EnterViewRoutine()
    {
        isViewing = true;
        pressESign.SetActive(false);

        player.canMove = false;
        player.isAutoMoving = true;

        // jalan ke target
        // jalan ke target
        while (Vector2.Distance(player.transform.position, moveTarget.position) > stopDistance)
        {
            Vector2 dir = (moveTarget.position - player.transform.position).normalized;
            player.rb.linearVelocity = new Vector2(dir.x * moveSpeed, player.rb.linearVelocity.y);
            player.animator.SetFloat("isWalking", Mathf.Abs(player.rb.linearVelocity.x));

            yield return null;
        }

        player.rb.linearVelocity = Vector2.zero;

        // 👇 FORCE HADAP DEPAN (SEKALI SAJA)
        if (forceFrontOnce)
        {
            player.animator.Play("IdleFrontNara");
            waitForMoveInput = true;   // 🔥 AKTIFKAN MODE NUNGGU INPUT
            
        }

        player.FreezePlayer();
        player.animator.SetFloat("isWalking", 0);


        yield return new WaitForSeconds(camSwitchDelay);

        // 🎥 switch ke view cam
        playerVCam.Priority = 0;
        viewVCam.Priority = 40;

        // ⬆️ object naik
        if (moveOnView != null)
        {
            StartCoroutine(
                MoveObjectY(
                    moveOnView,
                    viewObjectPos,
                    viewObjectPos + Vector3.up * moveYoffset
                )
            );
        }

        // ⬇️ object turun
        if (moveDownView != null)
        {
            StartCoroutine(
                MoveObjectY(
                    moveDownView,
                    viewObjectDownPos,
                    viewObjectDownPos + Vector3.down * moveYoffsetDown
                )
            );
        }




        player.Fade(1f, 0f, 0.5f);

        // ⏱️ stay di view cam
        yield return new WaitForSeconds(viewDuration);

        // auto balik (kalau mau manual saja, hapus baris ini)
        StartCoroutine(ReturnCameraToPlayer());
    }

    IEnumerator ReturnCameraToPlayer()
    {
        yield return new WaitForSeconds(returnDelay);

        playerVCam.Priority = 10;
        viewVCam.Priority = 0;

        // ⬇️ balik ke posisi awal
        if (moveOnView != null)
        {
            StartCoroutine(
                MoveObjectY(
                    moveOnView,
                    moveOnView.position,
                    viewObjectPos
                )
            );
        }

        if (moveDownView != null)
        {
            StartCoroutine(
                MoveObjectY(
                    moveDownView,
                    moveDownView.position,
                    viewObjectDownPos
                )
            );
        }




        player.Fade(0f, 1f, 0.5f);
        player.UnfreezePlayer();
        player.canMove = true;
        player.isAutoMoving = false;

        isViewing = false;
        if (inRange) pressESign.SetActive(true);



    }

    IEnumerator MoveObjectY(Transform target, Vector3 startPos, Vector3 targetPos)
    {
        float time = 0f;

        while (time < moveDuration)
        {
            time += Time.deltaTime;
            float t = time / moveDuration;

            target.position = Vector3.Lerp(startPos, targetPos, t);
            yield return null;
        }

        target.position = targetPos;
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
}

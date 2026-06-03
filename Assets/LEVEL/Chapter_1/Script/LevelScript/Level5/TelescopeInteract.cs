using UnityEngine;
using System.Collections;

public class TelescopeInteract : MonoBehaviour
{
    [Header("UI / Sign")]
    public GameObject pressESign;

    [Header("Target Transform")]
    public Transform targetPosition;   // 🔥 Titik tujuan dalam bentuk Transform
    public float moveSpeed = 3f;

   [Header("Camera Settings")]
    public Transform cameraV;     // Camera utama (player)
    public Transform cameraV2;    // Camera teleskop
    public float cameraMoveDuration = 1.2f;
    public float cameraDelay = 0.5f;


    private Vector3 originalCameraPos;
    private Vector3[] originalParallaxPos;


    [Header("Parallax Objects")]
    public Transform[] parallaxObjects;
    public float[] parallaxMultiplier;


    private bool inRange = false;
    private PlayerMove player;

    [Header("Camera Return Settings")]
    public float cameraReturnDuration = 1.0f;
    public float[] extraParallaxDown;

    private bool isDisabled = false;





    private void Start()
    {
        if (pressESign != null)
            pressESign.SetActive(false);
    }

    private void Update()
    {
        if (isDisabled) return;
        if (!inRange) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            StartAutoMove();
        }
    }

    private void StartAutoMove()
    {
        if (player == null || targetPosition == null) return;

        pressESign.SetActive(false);

        player.isAutoMoving = true;
        player.canMove = false;               // blok input player
        player.rb.gravityScale = 1f;          // jaga agar normal

        StopAllCoroutines();
        StartCoroutine(AutoMoveRoutine());
    }

    private System.Collections.IEnumerator AutoMoveRoutine()
    {
        while (Vector2.Distance(player.transform.position, targetPosition.position) > 0.1f)
        {
            // arah menuju target
            Vector2 dir = (targetPosition.position - player.transform.position).normalized;

            player.rb.linearVelocity = new Vector2(dir.x * moveSpeed, dir.y * moveSpeed);

            // anim jalan
            player.animator.SetFloat("isWalking", Mathf.Abs(player.rb.linearVelocity.x));

            // flip arah
            if (player.rb.linearVelocity.x > 0.1f) player.GetComponent<SpriteRenderer>().flipX = true;
            else if (player.rb.linearVelocity.x < -0.1f) player.GetComponent<SpriteRenderer>().flipX = false;

            yield return null;
        }

        // sampai → stop
        player.rb.linearVelocity = Vector2.zero;

        // hadap kiri
        player.GetComponent<SpriteRenderer>().flipX = false;

        StartCoroutine(MoveCameraSmooth());
        // stop anim jalan
        player.animator.SetFloat("isWalking", 0);

        // balikin kontrol player
        player.isAutoMoving = false;
        player.canMove = true;
    }

    IEnumerator MoveCameraSmooth()
    {
        yield return new WaitForSeconds(cameraDelay);

        Vector3 startPos = cameraV.position;
        Vector3 endPos = cameraV2.position;   // ⬅️ ganti target ke CameraV2

        Vector3[] parallaxStart = new Vector3[parallaxObjects.Length];
        for (int i = 0; i < parallaxObjects.Length; i++)
            parallaxStart[i] = parallaxObjects[i].position;

        originalCameraPos = startPos;

        originalParallaxPos = new Vector3[parallaxObjects.Length];
        for (int i = 0; i < parallaxObjects.Length; i++)
            originalParallaxPos[i] = parallaxObjects[i].position;

        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / cameraMoveDuration;

            // kamera lerp
            cameraV.position = Vector3.Lerp(startPos, endPos, t);

            // parallax lerp PERSIS seperti versi lama
            for (int i = 0; i < parallaxObjects.Length; i++)
            {
                float moveY = (endPos.y - startPos.y) * parallaxMultiplier[i];

                Vector3 pStart = parallaxStart[i];
                Vector3 pEnd = new Vector3(
                    pStart.x,
                    pStart.y + moveY,
                    pStart.z
                );

                parallaxObjects[i].position = Vector3.Lerp(pStart, pEnd, t);
            }

            yield return null;
        }
    }


    public void ReturnCameraToPlayer()
    {
        StopAllCoroutines();
        StartCoroutine(ReturnCameraRoutine());
    }

    IEnumerator ReturnCameraRoutine()
    {
        // jeda sebelum balik
        yield return new WaitForSeconds(0.5f);

        Vector3 startPos = cameraV.position;
        Vector3 endPos = originalCameraPos;

        float t = 0f;

        // simpan posisi awal cloud
        float[] startY = new float[parallaxObjects.Length];
        for (int i = 0; i < parallaxObjects.Length; i++)
            startY[i] = parallaxObjects[i].position.y;

        while (t < 1f)
        {
            t += Time.deltaTime / cameraReturnDuration;

            // kamera balik
            cameraV.position = Vector3.Lerp(startPos, endPos, t);

            // cloud turun per object
            for (int i = 0; i < parallaxObjects.Length; i++) 
            {
                float newY = Mathf.Lerp(
                    startY[i],
                    startY[i] - (extraParallaxDown[i] * parallaxMultiplier[i]),  // <--- per-object
                    t
                );

                parallaxObjects[i].position = new Vector3(
                    parallaxObjects[i].position.x,
                    newY,
                    parallaxObjects[i].position.z
                );
            }

            yield return null;
        }
        // 🚫 MATIKAN TELECOPE SETELAH SELESAI
        isDisabled = true;
        inRange = false;

        if (pressESign != null)
            pressESign.SetActive(false);

        // Optional tapi direkomendasikan
        GetComponent<Collider2D>().enabled = false;
    }








    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            inRange = true;
            player = other.GetComponent<PlayerMove>();
            if (pressESign != null) pressESign.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            inRange = false;
            if (pressESign != null) pressESign.SetActive(false);
        }
    }

    public void DisableTelescope()
    {
        isDisabled = true;
        inRange = false;

        if (pressESign != null)
            pressESign.SetActive(false);

        GetComponent<Collider2D>().enabled = false;
    }

}


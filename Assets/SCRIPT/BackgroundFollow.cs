using UnityEngine;

public class BackgroundFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform player;

    [Header("Follow Settings")]
    public bool followX = true;
    public bool followY = true;

    [Range(0f, 1f)]
    public float followStrengthX = 0.3f;

    [Range(0f, 1f)]
    public float followStrengthY = 0.1f;

    [Header("Smooth")]
    public float smoothSpeed = 5f;

    private Vector3 startPos;
    private Vector3 playerStartPos;

    void Start()
    {
        startPos = transform.position;

        if (player != null)
            playerStartPos = player.position;
    }

    void LateUpdate()
    {
        if (player == null)
            return;

        Vector3 distance = player.position - playerStartPos;

        float targetX = startPos.x;
        float targetY = startPos.y;

        if (followX)
            targetX += distance.x * followStrengthX;

        if (followY)
            targetY += distance.y * followStrengthY;

        Vector3 targetPos = new Vector3(
            targetX,
            targetY,
            transform.position.z
        );

        transform.position = Vector3.Lerp(
            transform.position,
            targetPos,
            smoothSpeed * Time.deltaTime
        );
    }
}
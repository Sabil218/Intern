using UnityEngine;

public class PointClickControllerPointClick : MonoBehaviour
{
    public Camera mainCamera;
    public LayerMask clickableLayers;
    public GameObject clickMarkerPrefab;
    public float markerLife = 0.6f;

    private PlayerMovePointClick player;

    void Start()
    {
        if (mainCamera == null) mainCamera = Camera.main;
        player = FindObjectOfType<PlayerMovePointClick>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            Vector3 wp = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            Vector2 worldPoint = new Vector2(wp.x, wp.y);

            if (clickMarkerPrefab != null)
            {
                GameObject g = Instantiate(clickMarkerPrefab, (Vector3)worldPoint, Quaternion.identity);
                Destroy(g, markerLife);
            }

            RaycastHit2D hit = Physics2D.Raycast(worldPoint, Vector2.zero, 0f, clickableLayers);
            bool clickedFreeMove = false;

            if (hit.collider != null)
            {
                if (hit.collider.CompareTag("FreeMoveZone") || hit.collider.CompareTag("Ladder"))
                    clickedFreeMove = true;

                if (hit.collider.CompareTag("SwitchZone"))
                {
                    LadderSwitcherPointClick ls = FindObjectOfType<LadderSwitcherPointClick>();
                    if (ls != null) ls.ActivateLadderFromSwitchZone();
                }
            }

            player?.SetMoveTarget(worldPoint, clickedFreeMove);
        }

        // 🔹 Klik kiri untuk berhenti jalan (opsional)
        if (Input.GetMouseButtonDown(0))
            player?.ClearTarget();
    }
}

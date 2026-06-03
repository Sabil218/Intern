using UnityEngine;

public class LadderSwitcher : MonoBehaviour
{
    [Header("Assign di Inspector")]
    [SerializeField] private Collider2D freeMoveZone;   // collider tangga (isTrigger)
    [SerializeField] private Collider2D lantai2Collider; // collider lantai 2 (solid)
    [SerializeField] private Rigidbody2D playerRb;

    [SerializeField] private KeyCode downKey = KeyCode.S;
    [SerializeField] private float jumpUpForce = 2f;

    private bool onLadder = false;

    private void Update()
    {
       //switch diganti ke switchzoneTrigger
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && onLadder)
        {
            // Player sudah sampai permukaan tangga → kasih dorongan ke atas
            playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, jumpUpForce);

            // langsung disable tangga & aktifkan lantai 2
            DeactivateLadder();

            Debug.Log("Player sampai permukaan, tangga dimatikan, lantai2 diaktifkan");
        }
    }

    private void ActivateLadder()
    {
        freeMoveZone.enabled = true;     // tangga aktif
        lantai2Collider.enabled = false; // lantai 2 mati
        onLadder = true;

        Debug.Log("Tangga aktif, lantai2 mati");
    }

    private void DeactivateLadder()
    {
        freeMoveZone.enabled = false;    // tangga mati
        lantai2Collider.enabled = true;  // lantai 2 nyala
        onLadder = false;

        Debug.Log("Tangga mati, lantai2 nyala");
    }

    public void ForceDeactivate()
    {
        DeactivateLadder();
    }

    public void ActivateLadderFromSwitchZone()
    {
        if (!onLadder)
        {
            ActivateLadder();
        }
    }


}

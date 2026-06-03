using UnityEngine;

public class LadderSwitcherPointClick : MonoBehaviour
{
    [Header("Assign di Inspector")]
    [SerializeField] private Collider2D freeMoveZone;
    [SerializeField] private Collider2D lantai2Collider;
    [SerializeField] private Rigidbody2D playerRb;

    [SerializeField] private float jumpUpForce = 2f;

    private bool onLadder = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && onLadder)
        {
            playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, jumpUpForce);
            DeactivateLadder();
        }
    }

    private void ActivateLadder()
    {
        freeMoveZone.enabled = true;
        lantai2Collider.enabled = false;
        onLadder = true;
    }

    private void DeactivateLadder()
    {
        freeMoveZone.enabled = false;
        lantai2Collider.enabled = true;
        onLadder = false;
    }

    public void ForceDeactivate()
    {
        DeactivateLadder();
    }

    public void ActivateLadderFromSwitchZone()
    {
        if (!onLadder)
            ActivateLadder();
    }
}

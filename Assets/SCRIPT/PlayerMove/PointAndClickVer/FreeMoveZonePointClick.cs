using UnityEngine;

public class FreeMoveZonePointClick : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerMovePointClick player = collision.GetComponent<PlayerMovePointClick>();
            if (player != null)
            {
                player.isInFreeMoveZone = true;
                player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
                player.GetComponent<Rigidbody2D>().gravityScale = 0f;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerMovePointClick player = collision.GetComponent<PlayerMovePointClick>();
            if (player != null)
            {
                player.isInFreeMoveZone = false;
                Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
                rb.gravityScale = 1f;
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);

                LadderSwitcherPointClick switcher = FindObjectOfType<LadderSwitcherPointClick>();
                if (switcher != null)
                    switcher.ForceDeactivate();
            }
        }
    }
}

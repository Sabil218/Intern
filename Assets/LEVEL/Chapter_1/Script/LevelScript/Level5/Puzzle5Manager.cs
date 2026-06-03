using UnityEngine;

public class Puzzle5Manager : MonoBehaviour
{
    public CloudPiece[] pieces;
    public TelescopeInteract telescope;  // referensi buat balikkan camera

    private bool finished = false;

    private void Update()
    {
        if (finished) return;

        // cek semua piece
        bool allPlaced = true;

        foreach (var p in pieces)
        {
            if (!p.isPlaced)
            {
                allPlaced = false;
                break;
            }
        }

        if (allPlaced)
        {
            finished = true;
            telescope.ReturnCameraToPlayer();
            telescope.DisableTelescope();
        }

    }
}

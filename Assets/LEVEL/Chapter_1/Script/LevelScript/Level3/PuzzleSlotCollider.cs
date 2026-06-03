using UnityEngine;

public class PuzzleSlotCollider : MonoBehaviour
{
    public string acceptPieceID;
    public bool isFilled = false;

    // Pastikan slot punya collider 2D
    private void Reset()
    {
        if (GetComponent<Collider2D>() == null)
            gameObject.AddComponent<BoxCollider2D>();
    }
}

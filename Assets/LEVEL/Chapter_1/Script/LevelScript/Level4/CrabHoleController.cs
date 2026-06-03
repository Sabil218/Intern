using UnityEngine;

public class CrabHoleController : MonoBehaviour
{
    [Header("Trigger Setting")]
    public Transform holeTarget; // target masuk ke hole

    private bool sequenceStarted = false;

    void Start()
    {
        // Kalau kamu butuh setup lain, taruh di sini
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Crab"))
        {
            CrabAI crab = other.GetComponent<CrabAI>();

            if (crab != null && crab.scared)
            {
                crab.TriggerGoToHole(holeTarget);
            }
        }
    }

    // Tambahkan function ini supaya tidak error
    public void StartCrabSequence()
    {
        if (sequenceStarted) return;

        sequenceStarted = true;

        Debug.Log("Crab sequence dimulai!");

    }
}

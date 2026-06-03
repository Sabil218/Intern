using UnityEngine;

public class StoneBalanceManager : MonoBehaviour
{
    public Rigidbody2D[] stones;

    public float stableTime = 2f;
    private float timer = 0f;
    private bool completed = false;

    void Update()
    {
        if (completed) return;

        bool allDynamic = true;
        bool allStable = true;

        foreach (var rb in stones)
        {
            if (rb.bodyType != RigidbodyType2D.Dynamic)
                allDynamic = false;

            if (rb.linearVelocity.magnitude > 0.05f ||
                Mathf.Abs(rb.angularVelocity) > 0.05f)
                allStable = false;
        }

        if (!allDynamic) return;

        if (allStable)
        {
            timer += Time.deltaTime;

            if (timer >= stableTime)
            {
                CompletePuzzle();
            }
        }
        else
        {
            timer = 0f;
        }
    }

    void CompletePuzzle()
    {
        completed = true;
        Debug.Log("Puzzle Selesai!");
    }
}
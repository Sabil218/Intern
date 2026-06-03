using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OffTargetZone : MonoBehaviour
{
   private PuzzleAnginController puzzle;

    void Start()
    {
        puzzle = FindObjectOfType<PuzzleAnginController>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(!other.CompareTag("Leaf"))return;

        Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
        if( rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;

            puzzle.LeafCleared(rb); // 🔥 INI YANG KURANG
        }

        other.enabled = false;

       
    }
}

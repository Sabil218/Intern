using UnityEngine;
using System.Collections;

public class DragManager : MonoBehaviour
{
    private Rigidbody2D selected;
    private Camera cam;

    private Vector2 offset;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        Vector2 mouse = cam.ScreenToWorldPoint(Input.mousePosition);

        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("CLICK DETECTED");

            RaycastHit2D hit = Physics2D.Raycast(mouse, Vector2.zero);

            if (hit.collider != null)
            {
                Debug.Log("KENA: " + hit.collider.name);

                if (hit.collider.CompareTag("Stone"))
                {
                    selected = hit.collider.GetComponent<Rigidbody2D>();

                    if (selected != null)
                    {
                        Debug.Log("BATU KEPILIH");

                        offset = selected.position - mouse;

                        selected.bodyType = RigidbodyType2D.Kinematic;
                        selected.linearVelocity = Vector2.zero;
                    }
                }
                else
                {
                    Debug.Log("KENA BUKAN BATU");
                }
            }
            else
            {
                Debug.Log("RAYCAST NULL");
            }
        }

        if (Input.GetMouseButton(0) && selected != null)
        {
            selected.transform.position = mouse + offset;
        }

        if (Input.GetMouseButtonUp(0) && selected != null)
        {
            selected.bodyType = RigidbodyType2D.Dynamic;
            selected.gravityScale = 2f;

            selected = null;
        }
    }
}
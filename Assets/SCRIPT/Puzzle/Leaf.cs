using UnityEngine;

public class Leaf : MonoBehaviour
{
    private Vector3 offset;
    private bool isDragging = false;
    private Vector3 startPos;

    public float removeDistance = 1.5f;
    private LeafManager manager;

    void Start()
    {
        manager = FindObjectOfType<LeafManager>();
    }

    void OnMouseDown()
    {
        isDragging = true;
        startPos = transform.position;

        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        offset = transform.position - new Vector3(mouseWorld.x, mouseWorld.y, 0);
    }

    void OnMouseDrag()
    {
        if (!isDragging) return;

        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        transform.position = new Vector3(mouseWorld.x, mouseWorld.y, 0) + offset;

        float dist = Vector3.Distance(startPos, transform.position);

        if (dist > removeDistance)
        {
            RemoveLeaf();
        }
    }

    void OnMouseUp()
    {
        isDragging = false;
    }

    void RemoveLeaf()
    {
        manager.OnLeafRemoved();
        Destroy(gameObject);
    }
}
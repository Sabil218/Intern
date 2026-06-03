using UnityEngine;

public class HorizontalMover : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 5f;      // bisa diatur dari Inspector
    public float targetX = -11f;  // titik tujuan

    private Vector3 startPos;     // simpan posisi awal
    private Vector3 targetPos;

    void Start()
    {
        // Simpan posisi awal dari Unity (tanpa diubah)
        startPos = transform.position;
        targetPos = new Vector3(targetX, startPos.y, startPos.z);
    }

    void Update()
    {
        // Gerak ke target
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPos,
            speed * Time.deltaTime
        );

        // Kalau sudah sampai target, balik ke awal
        if (transform.position == targetPos)
        {
            transform.position = startPos;
        }
    }
}

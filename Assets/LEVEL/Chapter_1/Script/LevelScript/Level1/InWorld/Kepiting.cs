using UnityEngine;

public class Kepiting : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    [SerializeField] private float destroyX = -10f; // posisi X batas kiri

    private bool moving = false;

    public void MoveLeft()
    {
        moving = true;
    }

    void Update()
    {
        if (moving)
        {
            transform.Translate(Vector2.left * speed * Time.deltaTime);

            if (transform.position.x < destroyX)
            {
                Destroy(gameObject);
            }
        }
    }
}

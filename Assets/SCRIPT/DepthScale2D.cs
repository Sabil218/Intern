using UnityEngine;

public class DepthScale2D : MonoBehaviour
{
    [Header("Y Range")]
    public float minY = -5f;
    public float maxY = 5f;

    [Header("Scale Range")]
    public float minScale = 0.7f;
    public float maxScale = 1.1f;

    private void LateUpdate()
    {
        float t = Mathf.InverseLerp(maxY, minY, transform.position.y);
        float scale = Mathf.Lerp(minScale, maxScale, t);

        // Baca scale X yang ada (bisa negatif untuk flip)
        float currentX = transform.localScale.x;
        float xSign = currentX >= 0 ? 1f : -1f;

        // Terapkan scale baru tapi pertahankan sign flip
        transform.localScale = new Vector3(scale * xSign, scale, 1f);
    }

    void OnEnable()
    {
        Debug.Log("Scene 2 behavior aktif 💥");
    }

    void OnDisable()
    {
        Debug.Log("Scene 2 behavior mati 💤");
    }
}
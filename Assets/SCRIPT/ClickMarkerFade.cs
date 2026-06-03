using UnityEngine;

public class ClickMarkerFade : MonoBehaviour
{
    private SpriteRenderer sr;
    public float fadeDuration = 0.6f; // sama kayak markerLife kamu
    private float timer = 0f;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        Color c = sr.color;
        c.a = 1f;
        sr.color = c;
    }

    void Update()
    {
        timer += Time.deltaTime;

        float alpha = Mathf.Lerp(1f, 0f, timer / fadeDuration);
        Color c = sr.color;
        c.a = alpha;
        sr.color = c;

        if (timer >= fadeDuration)
            Destroy(gameObject);
    }
}

using UnityEngine;
using UnityEngine.Events;

public class LeafManager : MonoBehaviour
{
    public int totalLeaf = 10;
    private int clearedLeaf = 0;

    [Range(0,1)] public float revealProgress = 0f;

    public SpriteRenderer chalkImage;
    public UnityEvent onComplete;

    void Start()
    {
        UpdateVisual();
    }

    public void OnLeafRemoved()
    {
        clearedLeaf++;

        revealProgress = (float)clearedLeaf / totalLeaf;
        UpdateVisual();

        if (clearedLeaf >= totalLeaf)
        {
            PuzzleComplete();
        }
    }

    void UpdateVisual()
    {
        Color c = chalkImage.color;
        c.a = revealProgress;
        chalkImage.color = c;
    }

    void PuzzleComplete()
    {
        Debug.Log("Gambar keluarga sudah terlihat");
        onComplete.Invoke();
    }
}
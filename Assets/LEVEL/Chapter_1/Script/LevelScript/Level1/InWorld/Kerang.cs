using UnityEngine;
using PrimeTween;

public class Kerang : MonoBehaviour
{
    [HideInInspector] public KerangController controller;
    [HideInInspector] public Sprite iconSprite;

    [SerializeField] private Transform visual;       // drag child "Visual"
    [SerializeField] private SpriteRenderer iconRenderer;
    [SerializeField] private GameObject iconObject;

    [Header("Kepiting Settings")]
    [SerializeField] private GameObject crabPrefab; // prefab kepiting
    [SerializeField] private Transform spawnPoint;  // posisi keluar kepiting

    
    

    public bool isSelected { get; private set; }
    private bool isMatched = false;

    private bool hasSpawnedCrab = false; // per kerang!
    public bool canSpawnCrab = false; // default false
    public GameObject Sign;

    private void Awake()
    {
        if (iconObject != null)
            iconObject.SetActive(false);

        if (Sign != null)
            Sign.SetActive(false);
    }

    public void SetIconSprite(Sprite sprite)
    {
        iconSprite = sprite;
        if (iconRenderer != null)
            iconRenderer.sprite = sprite;
    }

    private void OnMouseDown()
    {
        if (isMatched || isSelected) return;
        controller.SetSelected(this);
    }

    public void Show()
    {
        isSelected = true;
        Tween.ScaleX(visual, 0f, 0.15f).OnComplete(() => {
            if (iconObject != null) iconObject.SetActive(true);
            Tween.ScaleX(visual, 1f, 0.15f);
        });

        // 🔥 Spawn crab hanya kalau kerang ini salah satu yang dipilih controller
        if (canSpawnCrab && !hasSpawnedCrab && crabPrefab != null)
        {
            SpawnCrab();
            hasSpawnedCrab = true;
        }
    }

    public void Hide()
    {
        isSelected = false;
        Tween.ScaleX(visual, 0f, 0.15f).OnComplete(() => {
            if (iconObject != null) iconObject.SetActive(false);
            Tween.ScaleX(visual, 1f, 0.15f);
        });
    }

    public void Lock()
    {
        isMatched = true;
    }

    private void SpawnCrab()
    {
        GameObject crab = Instantiate(crabPrefab, spawnPoint.position, Quaternion.identity);

        // kasih script ke kepiting biar jalan ke kiri
        Kepiting mover = crab.GetComponent<Kepiting>();
        if (mover != null)
            mover.MoveLeft();
    }

    // trigger Sign
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && Sign != null)
        {
            Sign.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && Sign != null)
        {
            Sign.SetActive(false);
        }
    }
}

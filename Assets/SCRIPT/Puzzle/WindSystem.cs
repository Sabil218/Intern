using UnityEngine;

public class WindSystem : MonoBehaviour
{
    public GameObject leafPrefab;
    public Transform spawnArea;

    public float spawnInterval = 5f;
    public int maxLeaf = 10;

    private LeafManager manager;

    void Start()
    {
        manager = FindObjectOfType<LeafManager>();
        InvokeRepeating(nameof(SpawnLeaf), spawnInterval, spawnInterval);
    }

    void SpawnLeaf()
    {
        if (manager == null) return;

        if (manager.revealProgress >= 1f) return;

        int currentLeaf = FindObjectsOfType<Leaf>().Length;

        if (currentLeaf >= maxLeaf) return;

        Vector2 randomPos = new Vector2(
            Random.Range(-3f, 3f),
            Random.Range(-2f, 2f)
        );

        Instantiate(leafPrefab, randomPos, Quaternion.identity);
    }
}
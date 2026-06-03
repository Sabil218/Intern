using UnityEngine;

public class MovingClouds : MonoBehaviour
{
    public GameObject cloudPrefab;
    public Transform[] spawnPoints;

    private void Start()
    {
        foreach (Transform point in spawnPoints)
        {
            Instantiate(cloudPrefab, point.position, Quaternion.identity);
        }
    }
}

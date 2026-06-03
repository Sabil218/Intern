using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneGateTrigger : MonoBehaviour
{
    [Header("Scene Settings")]
    public string targetSceneName = "Scene2"; // nama scene tujuan

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        SceneManager.LoadScene(targetSceneName);
    }
}

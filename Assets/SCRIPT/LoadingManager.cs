using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LoadingManager : MonoBehaviour
{
    [SerializeField] private TMP_Text loadingText;
    [SerializeField] private string sceneToLoad = "MainScene"; // Ganti nama scene target
    [SerializeField] private float dotDelay = 0.5f; // Interval ganti titik
    [SerializeField] private float fakeDelay = 0.3f; // Delay akhir sebelum masuk scene

    private bool isLoading = true;

    void Start()
    {
        StartCoroutine(AnimateLoadingText());
        StartCoroutine(LoadSceneAsync());
    }

    IEnumerator AnimateLoadingText()
    {
        string baseText = "Loading";
        int dotCount = 0;

        while (isLoading)
        {
            dotCount = (dotCount + 1) % 4; // 0,1,2,3 → balik lagi
            loadingText.text = baseText + new string('.', dotCount);
            yield return new WaitForSeconds(dotDelay);
        }
    }

    IEnumerator LoadSceneAsync()
    {
        yield return new WaitForSeconds(1f); // Delay sebelum mulai (opsional)
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneToLoad);
        operation.allowSceneActivation = false;

        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);

            if (progress >= 1f)
            {
                yield return new WaitForSeconds(fakeDelay);
                isLoading = false; // stop animasi teks
                operation.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}

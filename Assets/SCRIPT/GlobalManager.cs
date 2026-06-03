    using UnityEngine;
    using UnityEngine.SceneManagement;

    public class GlobalManager : MonoBehaviour
    {
        private static GlobalManager instance;

        void Awake()
        {
            if (instance != null)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);

            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null) return;

            // Contoh: aktif di Scene2
            var scene2Script = player.GetComponent<DepthScale2D>();
            if (scene2Script != null)
                scene2Script.enabled = scene.name == "Chapter2";

            // Kalau mau banyak scene, copy pola ini
        }

        void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

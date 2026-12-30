using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Powerfish.LoadingSystem
{
    /// <summary>
    /// Bootstrap class that initializes the game and handles first-time setup.
    /// This should be placed in the initial scene that loads first.
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        [Header("Scene Settings")]
        [SerializeField] private string loadingSceneName = "LoadingScene";
        [SerializeField] private float initialDelay = 0.5f;
        [SerializeField] private bool skipLoadingSceneInEditor = false;

        [Header("Core Systems")]
        [SerializeField] private GameObject loadingManagerPrefab;
        [SerializeField] private GameObject poolManagerPrefab;
        [SerializeField] private GameObject gameManagerPrefab;
        [SerializeField] private GameObject boundaryManagerPrefab;
        [SerializeField] private GameObject uiManagerPrefab;
        [SerializeField] private GameObject scoreManagerPrefab;
        [SerializeField] private GameObject classTrackerPrefab;
        [SerializeField] private GameObject levelManagerPrefab;
        [SerializeField] private GameObject characterSelectionManagerPrefab;

        private void Start()
        {
            // Initialize game settings
            GameSettings.Initialize();

            // Start the game initialization process
            StartCoroutine(InitializeGame());
        }


        private IEnumerator InitializeGame()
        {
            // Wait a short amount of time before starting (for splash screens, etc)
            yield return new WaitForSeconds(initialDelay);

            // Instantiate core managers if not already present
            InstantiateManager<ObjectPoolSystem.PoolManager>(poolManagerPrefab);
            InstantiateManager<LoadingManager>(loadingManagerPrefab);
            InstantiateManager<GameManagement.GameManager>(gameManagerPrefab);
            InstantiateManager<GameManagement.ScoreManagement.ScoreManager>(scoreManagerPrefab);
            InstantiateManager<MapManagement.BoundaryManager>(boundaryManagerPrefab);
            InstantiateManager<UIManagement.UIManager>(uiManagerPrefab);
            InstantiateManager<ClassSystem.ClassTracker>(classTrackerPrefab);
            InstantiateManager<LevelManagement.LevelManager>(levelManagerPrefab);
            InstantiateManager<GameManagement.CharacterSelection.CharacterSelectionManager>(characterSelectionManagerPrefab);

            // In editor, we may want to skip the loading scene for testing
#if UNITY_EDITOR
            if (skipLoadingSceneInEditor)
            {
                // Directly load game scene (get the name from LoadingManager)
                var loadingManager = FindObjectOfType<LoadingManager>();
                string gameSceneName = "MainMenuScene"; // Default scene name

                if (loadingManager != null)
                {
                    // You would need to expose the game scene name from LoadingManager or store it in a config
                    // gameSceneName = loadingManager.GameSceneName;
                }

                Debug.Log("Skipping loading scene in editor, loading: " + gameSceneName);
                SceneManager.LoadScene(gameSceneName);
                yield break;
            }
#endif

            // Load the loading scene
            SceneManager.LoadScene(loadingSceneName);
        }

        private void InstantiateManager<T>(GameObject prefab) where T : MonoBehaviour
        {
            if (FindObjectOfType<T>() == null)
            {
                if (prefab != null)
                {
                    Instantiate(prefab);
                }
                else
                {
                    // Create a default manager if no prefab is provided
                    GameObject managerObj = new GameObject(typeof(T).Name);
                    managerObj.AddComponent<T>();
                    DontDestroyOnLoad(managerObj);
                }
            }
        }
    }     

    /// <summary>
    /// Settings class to handle game settings during loading
    /// </summary>
    public static class GameSettings
    {
        // Various game settings that need to be set up before the game starts
        public static bool EnableVFX { get; set; } = true;
        public static float MasterVolume { get; set; } = 1.0f;
        public static float MusicVolume { get; set; } = 0.8f;
        public static float SFXVolume { get; set; } = 1.0f;
        // public static int TargetFrameRate { get; set; } = 60;
        public static bool VSync { get; set; } = false;

        // Initialize game settings
        public static void Initialize()
        {
            // Load saved settings
            LoadSettings();

            // Apply settings
            ApplySettings();
        }

        private static void LoadSettings()
        {
            // Load settings from PlayerPrefs or other storage
            MasterVolume = PlayerPrefs.GetFloat("MasterVolume", 1.0f);
            MusicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.8f);
            SFXVolume = PlayerPrefs.GetFloat("SFXVolume", 1.0f);
            EnableVFX = PlayerPrefs.GetInt("EnableVFX", 1) == 1;
            // TargetFrameRate = PlayerPrefs.GetInt("TargetFrameRate", 60);
            VSync = PlayerPrefs.GetInt("VSync", 1) == 1;
        }

        private static void ApplySettings()
        {
            // Apply settings to the game
            // Application.targetFrameRate = TargetFrameRate;
            QualitySettings.vSyncCount = VSync ? 1 : 0;

            // Additional settings would be applied here
        }
    }
}
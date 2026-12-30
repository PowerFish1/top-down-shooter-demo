using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Powerfish.LoadingSystem
{
    /// <summary>
    /// Loading operation status
    /// </summary>
    public enum LoadingStates
    {
        NotStarted,
        InProgress,
        Completed,
        Failed
    }

    /// <summary>
    /// Interface for a loading operation that can be performed during the loading screen
    /// </summary>
    public interface ILoadingOperation
    {
        string Description { get; }
        float Progress { get; }
        LoadingStates LoadingStatus { get; }
        IEnumerator Execute();
    }

    /// <summary>
    /// Manager that handles the loading process and transitions between scenes
    /// </summary>
    public class LoadingManager : MonoBehaviour
    {
        public static LoadingManager Instance { get; private set; }

        [Header("Settings")]
        [SerializeField] private float minimumLoadingTime = 15f; // Minimum time to show loading screen
        [SerializeField] private string targetSceneName = "MainMenuScene";
        [SerializeField] private string loadingSceneName = "LoadingScene";

        // Property to access the current target scene name
        public string CurrentTargetScene => targetSceneName;

        // Events for communicating with LoadingController
        public event Action<string> OnOperationChanged;
        public event Action<float> OnProgressChanged;
        public event Action OnLoadingStarted;
        public event Action OnLoadingCompleted;

        private List<ILoadingOperation> _loadingOperations = new List<ILoadingOperation>();
        private bool _isLoading = false;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// Add a loading operation to be executed during the loading screen
        /// </summary>
        public void AddLoadingOperation(ILoadingOperation operation)
        {
            _loadingOperations.Add(operation);
        }

        /// <summary>
        /// Clear all currently registered loading operations
        /// </summary>
        public void ClearLoadingOperations()
        {
            _loadingOperations.Clear();
        }

        /// <summary>
        /// Load a new scene through the loading screen
        /// </summary>
        /// <param name="sceneName">The name of the scene to load</param>
        public void LoadScene(string sceneName)
        {
            if (_isLoading)
            {
                Debug.LogWarning("Cannot load scene while another scene is being loaded.");
                return;
            }
            // Clear any existing operations
            _loadingOperations.Clear();

            // Set the new target scene
            targetSceneName = sceneName;

            // First load the loading scene
            StartCoroutine(TransitionToLoadingScene());
        }

        private IEnumerator TransitionToLoadingScene()
        {
            // Load the loading scene
            AsyncOperation loadingSceneOperation = SceneManager.LoadSceneAsync(loadingSceneName);

            // Wait for loading scene to finish loading
            while (!loadingSceneOperation.isDone)
            {
                yield return null;
            }

            // The LoadingController in the loading scene will call StartLoading()
            // which will then load the target scene (gameSceneName)
        }

        /// <summary>
        /// Start the loading process to transition to the game scene
        /// </summary>
        public void StartLoading()
        {
            if (_isLoading) return;
            _isLoading = true;

            // Notify that loading has started
            OnLoadingStarted?.Invoke();

            // Start the loading coroutine
            StartCoroutine(LoadGameAsync());
        }

        private IEnumerator LoadGameAsync()
        {
            float startTime = Time.time;
            float overallProgress = 0f;

            // First phase: Load the game scene in the background
            AsyncOperation sceneLoadOperation = SceneManager.LoadSceneAsync(targetSceneName);
            sceneLoadOperation.allowSceneActivation = false; // Don't transition yet

            // Execute all pre-loading operations
            for (int i = 0; i < _loadingOperations.Count; i++)
            {
                var operation = _loadingOperations[i];
                OnOperationChanged?.Invoke(operation.Description);
                yield return StartCoroutine(operation.Execute());

                // Update overall progress
                overallProgress = (float)(i + 1) / (_loadingOperations.Count + 1); // +1 for scene loading
                OnProgressChanged?.Invoke(overallProgress);

                yield return new WaitForSeconds(0.05f); // Small delay between operations
            }

            // Wait for scene loading to complete
            while (!sceneLoadOperation.isDone && sceneLoadOperation.progress < 0.9f) // 0.9 is the max value before activation
            {
                overallProgress = (_loadingOperations.Count + sceneLoadOperation.progress) / (_loadingOperations.Count + 1);
                OnProgressChanged?.Invoke(overallProgress);
                OnOperationChanged?.Invoke("Loading game scene...");
                yield return null;
            }

            // Ensure we've met the minimum loading time for visual smoothness
            float elapsedTime = Time.time - startTime;
            if (elapsedTime < minimumLoadingTime)
            {
                OnOperationChanged?.Invoke("Finalizing...");
                OnProgressChanged?.Invoke(1f);
                yield return new WaitForSeconds(minimumLoadingTime - elapsedTime);
            }

            // Finally activate the scene
            sceneLoadOperation.allowSceneActivation = true;

            // Wait one frame for the scene to fully activate
            yield return null;

            // Notify that loading has completed
            OnLoadingCompleted?.Invoke();

            if (targetSceneName == "CombatScene")
            {
                GameManagement.GameManager.Instance.ChangeGameStatus(GameManagement.GameStates.Playing);
            }

            _isLoading = false;
        }

        /// <summary>
        /// Get the number of operations that will be performed during loading
        /// </summary>
        public int GetOperationCount()
        {
            return _loadingOperations.Count;
        }

        /// <summary>
        /// Check if loading is currently in progress
        /// </summary>
        public bool IsLoading()
        {
            return _isLoading;
        }
    }
}
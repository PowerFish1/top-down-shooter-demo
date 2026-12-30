using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Powerfish.LoadingSystem
{
    /// <summary>
    /// Controls the loading scene UI and handles initialization of loading operations
    /// </summary>
    public class LoadingController : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject loadingScreen;
        [SerializeField] private Slider progressBar;
        [SerializeField] private Text progressText;
        [SerializeField] private Text operationText;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private GameObject loadingIcon;
        [SerializeField] private Text targetSceneText; // Optional: show what's being loaded

        [Header("Loading Settings")]
        [SerializeField] private Sprite[] loadingBackgrounds;

        private LoadingManager _loadingManager;

        private void Awake()
        {
            SetupLoadingScreen();
        }

        private void SetupLoadingScreen()
        {
            // Randomly choose a background if available
            if (loadingBackgrounds != null && loadingBackgrounds.Length > 0 && backgroundImage != null)
            {
                int randomIndex = Random.Range(0, loadingBackgrounds.Length);
                backgroundImage.sprite = loadingBackgrounds[randomIndex];
            }

            // Reset UI elements
            if (progressBar != null)
                progressBar.value = 0f;

            if (progressText != null)
                progressText.text = "0%";

            if (operationText != null)
                operationText.text = "Initializing...";

            // Setup loading icon animation if needed
            if (loadingIcon != null)
                StartCoroutine(AnimateLoadingIcon());
        }

        private IEnumerator AnimateLoadingIcon()
        {
            while (true)
            {
                loadingIcon.transform.Rotate(0, 0, -120 * Time.deltaTime); // Rotate loading icon
                yield return null;
            }
        }

        private void Start()
        {
            // Find the loading manager
            _loadingManager = LoadingManager.Instance;
            if (_loadingManager == null)
            {
                Debug.LogError("LoadingManager instance not found. Ensure it is created by GameBootstrap.");
                return;
            }

            // Subscribe to loading manager events
            _loadingManager.OnProgressChanged += UpdateProgress;
            _loadingManager.OnOperationChanged += UpdateOperationText;
            _loadingManager.OnLoadingCompleted += OnLoadingCompleted;
            _loadingManager.OnLoadingStarted += OnLoadingStarted;

            // Show loading screen
            if (loadingScreen != null)
            {
                loadingScreen.SetActive(true);
            }

            // Show target scene name if applicable
            if (targetSceneText != null)
            {
                targetSceneText.text = $"Loading {_loadingManager.CurrentTargetScene}...";
            }

            // The operations were added by LevelLoadingController in Awake
            // Now we can start the loading process
            StartCoroutine(DelayedStartLoading());
        }

        private IEnumerator DelayedStartLoading()
        {
            // Small delay to make sure all operations are added
            yield return new WaitForSeconds(0.1f);

            // Start the loading process
            _loadingManager.StartLoading();
        }

        private void OnDestroy()
        {
            // Unsubscribe from events when destroyed
            if (_loadingManager != null)
            {
                _loadingManager.OnProgressChanged -= UpdateProgress;
                _loadingManager.OnOperationChanged -= UpdateOperationText;
                _loadingManager.OnLoadingCompleted -= OnLoadingCompleted;
                _loadingManager.OnLoadingStarted -= OnLoadingStarted;
            }
        }

        private void UpdateProgress(float progress)
        {
            if (progressBar != null)
                progressBar.value = progress;

            if (progressText != null)
                progressText.text = $"{Mathf.FloorToInt(progress * 100)}%";
        }

        private void UpdateOperationText(string text)
        {
            if (operationText != null)
                operationText.text = text;
        }

        private void OnLoadingStarted()
        {
            // Additional actions when loading starts
        }

        private void OnLoadingCompleted()
        {
            // Hide loading screen when completed
            if (loadingScreen != null)
            {
                loadingScreen.SetActive(false);
            }
        }
    }
}
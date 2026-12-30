using Powerfish.CoreSystem.CoreComponents;
using Powerfish.GameManagement;
using Powerfish.GameManagement.ScoreManagement;
using Powerfish.LevelManagement;
using Powerfish.ObjectPoolSystem;
using Powerfish.UIManagement.Controllers;
using Powerfish.UIManagement.Elements;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Powerfish.UIManagement
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [Header("Canvas References")]
        [SerializeField] private Canvas entitiesCanvas;
        [SerializeField] private Canvas userCanvas;
        [SerializeField] private Canvas globalCanvas;

        [Header("Entity UI Prefabs")]
        [SerializeField] private GameObject statDashboardUIPrefab;
        [SerializeField] private GameObject starLevelDashboardUIPrefab;

        [Header("User UI Prefabs")]
        [SerializeField] private GameObject scoreDashboardUIPrefab;
        [SerializeField] private GameObject completedPanelPrefab;
        [SerializeField] private GameObject failedPanelPrefab;
        [SerializeField] private GameObject itemsPanelPrefab;
        [SerializeField] private GameObject pausedPanelPrefab;
        [SerializeField] private GameObject playerMarketPanelPrefab;
        [SerializeField] private GameObject nextWaveUIPrefab;
        [SerializeField] private GameObject waveInformationUIPrefab;
        [SerializeField] private GameObject classesPanelPrefab;
        [SerializeField] private GameObject characterDetailsUIPrefab;
        [SerializeField] private GameObject itemSelectionPanelUIPrefab;

        [Header("Global UI Prefabs")]
        [SerializeField] private PopupUI popupUIPrefab;

        // UI Element containers
        public readonly Dictionary<GameObject, EntityUIElements> entityUIElements = new Dictionary<GameObject, EntityUIElements>();
        public UserUIElements UserUIElements { get; private set; }
        private GlobalUIElements gloabalUIElements;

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

            InitializeCanvases();
        }

        private void Start()
        {
            LevelManager.Instance.OnLevelStatusChanged += HandleLevelStatusChanged;
            GameManager.Instance.OnGameStatusChanged += HandleGameStatusChanged;
        }

        private void HandleLevelStatusChanged(LevelStates status)
        {
            if (status == LevelStates.Active)
            {
                ShowItemsPanel(true);
                ShowClassesPanel(true);

            }
            else if (status == LevelStates.NotActive)
            {
                ShowItemsPanel(false);
                ShowClassesPanel(false);
                ShowScoreDashboardUI(false);
                ShowPlayerMarketPanel(false);
            }
        }

        private void HandleGameStatusChanged(GameStates status)
        {
            if (status == GameStates.MainMenu || status == GameStates.NotStarted)
            {
                ShowEntitiesUI(false);
                ShowUserUI(false);
                ShowGlobalUI(false);
            }
            else if (status == GameStates.Playing)
            {
                ShowEntitiesUI(true);
                ShowUserUI(true);
                ShowGlobalUI(true);

            }
        }

        private void InitializeCanvases()
        {
            if (entitiesCanvas != null) entitiesCanvas.sortingOrder = 5;


            // Ensure canvases are properly ordered
            if (userCanvas != null) userCanvas.sortingOrder = 10;
            InitializeUserCanvas();


            if (globalCanvas != null) globalCanvas.sortingOrder = 15;
            InitializeGlobalCanvas();
        }

        #region Entity UI Management

        /// <summary>
        /// Registers a GameObject to the UIManager.
        /// </summary>
        public void RegisterEntity(GameObject obj)
        {
            if (obj == null) return;

            if (entityUIElements.ContainsKey(obj)) return;

            Stats entityStats = obj.GetComponentInChildren<Stats>();
            if (entityStats == null) return;

            EntityUIElements elements = new EntityUIElements();
            CreateStatDashboardUI(obj, entityStats, elements);

            if (obj.CompareTag("Character") || obj.CompareTag("BenchedCharacter"))
            {
                MergeRegistrar mergeRegistrar = obj.GetComponentInChildren<MergeRegistrar>();
                if (mergeRegistrar == null) return;

                CreateStarLevelDashboardUI(obj, mergeRegistrar, elements);
            }

            entityUIElements[obj] = elements;
        }


        /// <summary>
        /// Unregisters a GameObject from the UIManager.
        /// </summary>
        public void UnregisterEntity(GameObject obj)
        {
            if (obj == null) return;

            if (entityUIElements.TryGetValue(obj, out EntityUIElements elements))
            {
                elements.Cleanup();
                entityUIElements.Remove(obj);
            }
        }


        /// <summary>
        /// Creates and initializes the stat dashboard UI for the given entity.
        /// </summary>
        private void CreateStatDashboardUI(GameObject entity, Stats stats, EntityUIElements elements)
        {
            if (statDashboardUIPrefab == null || entitiesCanvas == null) return;

            var prefabComponent = statDashboardUIPrefab.GetComponent<StatDashboardUI>();
            if (prefabComponent == null) return;

            var statDashboardUIObj = PoolManager.Instance.MainPools.GetObject(prefabComponent);
            statDashboardUIObj.transform.SetParent(entitiesCanvas.transform, false);

            // Get the component from the instantiated object, not the prefab
            var statDashboardUI = statDashboardUIObj.GetComponent<StatDashboardUI>();
            elements.StatDashboardUI = statDashboardUI;
            statDashboardUI.Initialize(entity, stats);
        }

        /// <summary>
        /// Creates and initializes the star level dashboard UI for the given character entity.
        /// </summary>
        private void CreateStarLevelDashboardUI(GameObject entity, MergeRegistrar mergeRegistrar, EntityUIElements elements)
        {
            if (starLevelDashboardUIPrefab == null || entitiesCanvas == null) return;

            var prefabComponent = starLevelDashboardUIPrefab.GetComponent<StarLevelDashboardUI>();
            if (prefabComponent == null) return;

            var starLevelDashboardUIObj = PoolManager.Instance.MainPools.GetObject(prefabComponent);
            starLevelDashboardUIObj.transform.SetParent(entitiesCanvas.transform, false);

            // Get the component from the instantiated object, not the prefab
            var starLevelDashboardUI = starLevelDashboardUIObj.GetComponent<StarLevelDashboardUI>();
            elements.StarLevelDashboardUI = starLevelDashboardUI;
            starLevelDashboardUI.Initialize(entity, mergeRegistrar);
        }
        #endregion

        #region User UI Management

        private void InitializeUserCanvas()
        {
            if (userCanvas == null) return;

            UserUIElements = new UserUIElements();

            CreateScoreDashboard();
            CreateCompletedPanel();
            CreateFailedPanel();
            CreateItemsPanel();
            CreatePausedPanel();
            CreatePlayerMarketPanel();
            CreateNextWaveUI();
            CreateWaveInformationUI();
            CreateClassesPanel();
            CreateCharacterDetailsUI();
            CreateItemSelectionPanelUI();
        }

        private void UnregisterUser()
        {
            if (UserUIElements != null)
            {
                UserUIElements.Cleanup();
                UserUIElements = null;
            }
        }

        private void CreateScoreDashboard()
        {
            if (scoreDashboardUIPrefab == null || userCanvas == null) return;

            GameObject scoreDashboardUIObj = Instantiate(scoreDashboardUIPrefab, userCanvas.transform, false);
            var scoreDashboardUI = scoreDashboardUIObj.GetComponent<ScoreDashboardUI>();
            if (scoreDashboardUI != null)
            {
                UserUIElements.ScoreDashboardUI = scoreDashboardUI;
                scoreDashboardUI.Initialize();
                ScoreManager.Instance.OnScoreUpdated += scoreDashboardUI.UpdateScore;
                scoreDashboardUIObj.gameObject.SetActive(false); // Initially hidden
            }
        }

        private void CreateCompletedPanel()
        {
            if (completedPanelPrefab == null || userCanvas == null) return;

            GameObject completedPanelObj = Instantiate(completedPanelPrefab);
            completedPanelObj.transform.SetParent(userCanvas.transform, false);

            var completedPanelController = completedPanelObj.GetComponent<CompletedPanelController>();
            if (completedPanelController != null)
            {
                UserUIElements.CompletedPanel = completedPanelController;
                completedPanelObj.SetActive(false); // Initially hidden
            }
        }

        private void CreateFailedPanel()
        {
            if (failedPanelPrefab == null || userCanvas == null) return;

            GameObject failedPanelObj = Instantiate(failedPanelPrefab);
            failedPanelObj.transform.SetParent(userCanvas.transform, false);

            var failedPanelController = failedPanelObj.GetComponent<FailedPanelController>();
            if (failedPanelController != null)
            {
                UserUIElements.FailedPanel = failedPanelController;
                failedPanelObj.SetActive(false); // Initially hidden
            }
        }
        private void CreateItemsPanel()
        {
            if (itemsPanelPrefab == null || userCanvas == null) return;
            GameObject itemsPanelObj = Instantiate(itemsPanelPrefab);
            itemsPanelObj.transform.SetParent(userCanvas.transform, false);
            // Assuming there's an ItemsPanelController script to manage this panel
            var itemsPanelController = itemsPanelObj.GetComponent<Controllers.ItemsPanelController>();
            if (itemsPanelController != null)
            {
                UserUIElements.ItemsPanelController = itemsPanelController;
                itemsPanelObj.SetActive(false); // Initially hidden
            }
        }

        private void CreatePausedPanel()
        {
            if (pausedPanelPrefab == null || userCanvas == null) return;

            GameObject pausedPanelObj = Instantiate(pausedPanelPrefab);
            pausedPanelObj.transform.SetParent(userCanvas.transform, false);

            var pausedPanelController = pausedPanelObj.GetComponent<PausedPanelController>();
            if (pausedPanelController != null)
            {
                UserUIElements.PausedPanel = pausedPanelController;
                pausedPanelObj.SetActive(false); // Initially hidden
            }
        }

        private void CreatePlayerMarketPanel()
        {
            if (playerMarketPanelPrefab == null || userCanvas == null) return;
            GameObject playerMarketPanelObj = Instantiate(playerMarketPanelPrefab);
            playerMarketPanelObj.transform.SetParent(userCanvas.transform, false);
            // Assuming there's a PlayerMarketPanelController script to manage this panel
            var playerMarketPanelController = playerMarketPanelObj.GetComponent<PlayerMarketPanelController>();
            if (playerMarketPanelController != null)
            {
                UserUIElements.PlayerMarketPanel = playerMarketPanelController;
                UserUIElements.PlayerMarketPanel.gameObject.SetActive(false); // Initially hidden
            }
        }

        private void CreateNextWaveUI()
        {
            if (nextWaveUIPrefab == null || userCanvas == null) return;
            GameObject nextWaveUIObj = Instantiate(nextWaveUIPrefab, userCanvas.transform, false);
            var nextWaveUI = nextWaveUIObj.GetComponent<NextWaveUI>();
            if (nextWaveUI != null)
            {
                UserUIElements.NextWaveUI = nextWaveUI;
                UserUIElements.NextWaveUI.gameObject.SetActive(false); // Initially hidden
            }
        }

        private void CreateWaveInformationUI()
        {
            if (waveInformationUIPrefab == null || userCanvas == null) return;
            GameObject waveInformationUIObj = Instantiate(waveInformationUIPrefab, userCanvas.transform, false);
            var waveInformationUI = waveInformationUIObj.GetComponent<WaveInformationUI>();
            if (waveInformationUI != null)
            {
                UserUIElements.WaveInformationUI = waveInformationUI;
            }
        }

        private void CreateClassesPanel()
        {
            if (classesPanelPrefab == null || userCanvas == null) return;
            GameObject classesPanelUIObj = Instantiate(classesPanelPrefab, userCanvas.transform, false);
            var classesPanelController = classesPanelUIObj.GetComponent<Controllers.ClassesPanelController>();
            if (classesPanelController != null)
            {
                UserUIElements.ClassesPanelController = classesPanelController;
            }
        }

        private void CreateCharacterDetailsUI()
        {
            if (characterDetailsUIPrefab == null || userCanvas == null) return;
            GameObject characterDetailsUIObj = Instantiate(characterDetailsUIPrefab, userCanvas.transform, false);
            var characterDetailsUI = characterDetailsUIObj.GetComponent<CharacterDetailsUI>();
            if (characterDetailsUI != null)
            {
                UserUIElements.CharacterDetailsUI = characterDetailsUI;
                UserUIElements.CharacterDetailsUI.gameObject.SetActive(false); // Initially hidden
            }
        }

        private void CreateItemSelectionPanelUI()
        {
            if (itemSelectionPanelUIPrefab == null || userCanvas == null) return;

            GameObject itemSelectionPanelUIObj = Instantiate(itemSelectionPanelUIPrefab, userCanvas.transform, false);
            var itemSelectionPanelUI = itemSelectionPanelUIObj.GetComponent<ItemSelectionPanelController>();
            if (itemSelectionPanelUI != null)
            {
                UserUIElements.ItemSelectionPanelUI = itemSelectionPanelUI;
                UserUIElements.ItemSelectionPanelUI.gameObject.SetActive(false); // Initially hidden
            }
        }

        #endregion

        #region Global UI Management

        public void InitializeGlobalCanvas()
        {
            if (globalCanvas == null) return;

            gloabalUIElements = new GlobalUIElements();
        }
        #endregion

        #region Public Methods
        public void ShowEntitiesUI(bool show)
        {
            if (entitiesCanvas != null)
                entitiesCanvas.gameObject.SetActive(show);
        }
        public void ShowUserUI(bool show)
        {
            if (userCanvas != null)
            {
                userCanvas.gameObject.SetActive(show);

                ShowScoreDashboardUI(show);
                ShowNextWaveUI(show);
                ShowWaveInformationUI(show);
            }
        }
        public void ShowGlobalUI(bool show)
        {
            if (globalCanvas != null)
                globalCanvas.gameObject.SetActive(show);
        }

        public void ShowScoreDashboardUI(bool show)
        {
            if (UserUIElements?.ScoreDashboardUI != null)
            {
                try
                {
                    UserUIElements.ScoreDashboardUI.gameObject.SetActive(show);
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Error showing ScoreDashboardUI: {ex.Message}");
                }
            }
        }
        public void ShowCompletedPanel(bool show)
        {
            if (UserUIElements?.CompletedPanel != null)
            {
                try
                {
                    UserUIElements.CompletedPanel.gameObject.SetActive(show);
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Error showing CompletedPanel: {ex.Message}");
                }
            }
        }
        public void ShowFailedPanel(bool show)
        {
            if (UserUIElements.FailedPanel != null)
            {
                try
                {
                    UserUIElements.FailedPanel.gameObject.SetActive(show);
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Error showing FailedPanel: {ex.Message}");
                }
            }
        }
        public void ShowItemsPanel(bool show)
        {
            if (UserUIElements?.ItemsPanelController != null)
            {
                try
                {
                    UserUIElements.ItemsPanelController.gameObject.SetActive(show);
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Error showing ItemsPanel: {ex.Message}");
                }
            }
        }

        public void ShowPausedPanel(bool show)
        {
            if (UserUIElements.PausedPanel != null)
            {
                try
                {
                    UserUIElements.PausedPanel.gameObject.SetActive(show);
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Error showing PausedPanel: {ex.Message}");
                }
            }
        }

        public void ShowPlayerMarketPanel(bool show)
        {
            if (UserUIElements.PlayerMarketPanel != null)
            {
                try
                {
                    UserUIElements.PlayerMarketPanel.gameObject.SetActive(show);
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Error showing PlayerMarketPanel: {ex.Message}");
                }
            }
        }

        public void ShowNextWaveUI(bool show)
        {
            if (UserUIElements?.NextWaveUI != null)
            {
                try
                {
                    UserUIElements.NextWaveUI.gameObject.SetActive(show);
                    UserUIElements.NextWaveUI.enabled = show;
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Error showing NextWaveUI: {ex.Message}");
                }
            }
        }

        public void ShowWaveInformationUI(bool show)
        {
            if (UserUIElements?.WaveInformationUI != null)
            {
                try
                {
                    UserUIElements.WaveInformationUI.gameObject.SetActive(show);
                    UserUIElements.WaveInformationUI.enabled = show;
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Error showing WaveInformationUI: {ex.Message}");
                }
            }
        }

        public void ShowClassesPanel(bool show)
        {
            if (UserUIElements?.ClassesPanelController != null)
            {
                try
                {
                    UserUIElements.ClassesPanelController.gameObject.SetActive(show);
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Error showing ClassesPanel: {ex.Message}");
                }
            }
        }

        public void ShowCharacterDetailsUI(bool show)
        {
            if (UserUIElements?.CharacterDetailsUI != null)
            {
                try
                {
                    UserUIElements.CharacterDetailsUI.gameObject.SetActive(show);
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Error showing CharacterDetailsUI: {ex.Message}");
                }
            }
        }

        public void ShowItemSelectionPanelUI(bool show)
        {
            if (UserUIElements?.ItemSelectionPanelUI != null)
            {
                try
                {
                    UserUIElements.ItemSelectionPanelUI.gameObject.SetActive(show);
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Error showing ItemSelectionPanelUI: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Shows a popup at the specified world position
        /// </summary>
        public void ShowPopup(string message, Vector3 worldPosition, PopupType type = PopupType.Neutral, Sprite icon = null, Color? customColor = null)
        {
            if (popupUIPrefab == null || globalCanvas == null)
            {
                Debug.LogWarning("PopupUI prefab or globalCanvas is not assigned!");
                return;
            }

            try
            {
                // Get popup from pool
                PopupUI popup = PoolManager.Instance.MainPools.GetObject(popupUIPrefab);
                popup.transform.SetParent(globalCanvas.transform, false);

                // Initialize popup
                popup.Initialize(message, type, icon, customColor);

                // Show at world position
                popup.Show(worldPosition);
            }
            catch (Exception ex)
            {
                Debug.LogError($"Error showing popup: {ex.Message}");
            }
        }

        /// <summary>
        /// Shows a damage popup at the specified world position
        /// </summary>
        public void ShowDamagePopup(float damageAmount, Vector3 worldPosition, bool isCritical = false, bool isExplosion = false, Sprite critIcon = null)
        {
            string message = Mathf.RoundToInt(damageAmount).ToString();
            PopupType type = isCritical ? PopupType.CriticalDamage : PopupType.Damage;

            // Apply offset for explosion damage to prevent overlap with direct hit damage
            Vector3 offset = isExplosion ? new Vector3(1f, 0.7f, 0f) : Vector3.zero;
            ShowPopup(message, worldPosition + offset, type, isCritical ? critIcon : null);
        }

        /// <summary>
        /// Shows a heal popup at the specified world position
        /// </summary>
        public void ShowHealPopup(float healAmount, Vector3 worldPosition, Sprite healIcon = null)
        {
            string message = "+" + Mathf.RoundToInt(healAmount).ToString();
            ShowPopup(message, worldPosition, PopupType.Heal, healIcon);
        }

        /// <summary>
        /// Shows a lifesteal popup at the specified world position
        /// </summary>
        public void ShowLifestealPopup(float lifestealAmount, Vector3 worldPosition, Sprite lifestealIcon = null)
        {
            string message = "+" + Mathf.RoundToInt(lifestealAmount).ToString();
            ShowPopup(message, worldPosition, PopupType.Lifesteal, lifestealIcon);
        }

        /// <summary>
        /// Shows a dodge popup at the specified world position
        /// </summary>
        public void ShowDodgePopup(Vector3 worldPosition, Sprite dodgeIcon = null)
        {
            ShowPopup("DODGE!", worldPosition, PopupType.Dodge, dodgeIcon);
        }


        #endregion

        private void OnDestroy()
        {
            UnregisterUser();

            foreach (var kvp in entityUIElements)
            {
                kvp.Value.Cleanup();
            }
            entityUIElements.Clear();

            LevelManager.Instance.OnLevelStatusChanged -= HandleLevelStatusChanged;
            GameManager.Instance.OnGameStatusChanged -= HandleGameStatusChanged;
        }

    }

    #region UI Element Classes

    /// <summary>
    /// Base class for UI elements associated with entities.
    /// </summary>
    public class EntityUIElements
    {
        public StatDashboardUI StatDashboardUI { get; set; }

        public StarLevelDashboardUI StarLevelDashboardUI { get; set; }

        public void Cleanup()
        {
            if (PoolManager.Instance?.MainPools != null)
            {
                // Return object to pool instead of destroying it
                if (StatDashboardUI != null)
                {
                    StatDashboardUI.transform.position = new Vector3(666, 666, 666); // Move off-screen to avoid rendering issues
                    PoolManager.Instance.MainPools.ReturnObject(StatDashboardUI);
                }

                if (StarLevelDashboardUI != null)
                {
                    StarLevelDashboardUI.transform.position = new Vector3(666, 666, 666); // Move off-screen to avoid rendering issues
                    PoolManager.Instance.MainPools.ReturnObject(StarLevelDashboardUI);
                }
            }
            else
            {
                // Fallback to destruction if no pool available
                if (StatDashboardUI != null) UnityEngine.Object.Destroy(StatDashboardUI.gameObject);

                if (StarLevelDashboardUI != null) UnityEngine.Object.Destroy(StarLevelDashboardUI.gameObject);
            }
        }
    }


    /// <summary>
    /// Base class for UI elements associated withpublic class UserUIElements
    /// 
    public class UserUIElements
    {
        public ScoreDashboardUI ScoreDashboardUI { get; set; }
        public CompletedPanelController CompletedPanel { get; set; }
        public FailedPanelController FailedPanel { get; set; }
        public ItemsPanelController ItemsPanelController { get; set; }
        public PausedPanelController PausedPanel { get; set; }
        public PlayerMarketPanelController PlayerMarketPanel { get; set; }
        public NextWaveUI NextWaveUI { get; set; }
        public WaveInformationUI WaveInformationUI { get; set; }
        public ClassesPanelController ClassesPanelController { get; set; }
        public CharacterDetailsUI CharacterDetailsUI { get; set; }
        public ItemSelectionPanelController ItemSelectionPanelUI { get; set; }


        public void Cleanup()
        {
            if (ScoreDashboardUI != null)
            {
                UnityEngine.Object.Destroy(ScoreDashboardUI.gameObject);
                ScoreDashboardUI = null;
            }

            if (CompletedPanel != null)
            {
                UnityEngine.Object.Destroy(CompletedPanel.gameObject);
                CompletedPanel = null;
            }

            if (FailedPanel != null)
            {
                UnityEngine.Object.Destroy(FailedPanel.gameObject);
                FailedPanel = null;
            }

            if (ItemsPanelController != null)
            {
                UnityEngine.Object.Destroy(ItemsPanelController.gameObject);
                ItemsPanelController = null;
            }

            if (PausedPanel != null)
            {
                UnityEngine.Object.Destroy(PausedPanel.gameObject);
                PausedPanel = null;
            }

            if (PlayerMarketPanel != null)
            {
                UnityEngine.Object.Destroy(PlayerMarketPanel.gameObject);
                PlayerMarketPanel = null;
            }

            if (NextWaveUI != null)
            {
                UnityEngine.Object.Destroy(NextWaveUI.gameObject);
                NextWaveUI = null;
            }

            if (WaveInformationUI != null)
            {
                UnityEngine.Object.Destroy(WaveInformationUI.gameObject);
                WaveInformationUI = null;
            }

            if (ClassesPanelController != null)
            {
                UnityEngine.Object.Destroy(ClassesPanelController.gameObject);
                ClassesPanelController = null;
            }

            if (CharacterDetailsUI != null)
            {
                UnityEngine.Object.Destroy(ClassesPanelController.gameObject);
                CharacterDetailsUI = null;
            }

            if (ItemSelectionPanelUI != null)
            {
                UnityEngine.Object.Destroy(ItemSelectionPanelUI.gameObject);
                ItemSelectionPanelUI = null;
            }
        }
    }


    /// <summary>
    /// Base class for global UI elements.
    /// </summary>
    public class GlobalUIElements
    {
        public void Cleanup()
        {
        }
    }
    #endregion
}
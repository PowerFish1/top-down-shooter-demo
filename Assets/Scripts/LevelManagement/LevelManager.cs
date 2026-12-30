using Powerfish.GameManagement.ScoreManagement;
using Powerfish.LevelManagement.Data;
using Powerfish.MapManagement;
using Powerfish.ObjectPoolSystem;
using Powerfish.SpawnerSystem;
using Powerfish.UIManagement;
using Powerfish.Utilities;
using Powerfish.EntitySystem.Character;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Powerfish.LevelManagement
{
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance { get; private set; }

        [field: SerializeField] public D_LevelSettings LevelSettingsData { get; private set; }
        [field: SerializeField] public LevelStates CurrentLevelStatus { get; private set; } = LevelStates.NotActive;
        [field: SerializeField] public Wave CurrentWave { get; private set; }

        public event Action<LevelStates> OnLevelStatusChanged;

        private readonly List<Coroutine> activeBatchCoroutines = new List<Coroutine>();
        private Coroutine waveDurationCoroutine;
        [SerializeField] private int currentWaveIndex = -1;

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
        /// Update the current wave status and trigger associated behaviors
        /// </summary>
        public void ChangeLevelStatus(LevelStates status)
        {
            CurrentLevelStatus = status;
            OnLevelStatusChanged?.Invoke(CurrentLevelStatus);

            // Call the method to handle the wave status change
            LevelStatusBehaviour(CurrentLevelStatus);
        }


        /// <summary>
        /// Wave status behavior handling
        /// </summary>
        private void LevelStatusBehaviour(LevelStates status)
        {
            switch (status)
            {
                case LevelStates.NotActive:
                    // Handle not active here
                    {
                        ResetLevelSettings();
                    }
                    break;
                case LevelStates.Active:
                    // Handle active here
                    {
                        ScoreManager.Instance.InitializeLevel(LevelSettingsData.LevelName);
                        StartLevel();
                    }
                    break;
                case LevelStates.WaitingForStart:
                    // Handle not started state
                    {
                        TimeManager.UnfreezeTime();
                    }
                    break;
                case LevelStates.Started:
                    // Handle loading state
                    {
                        TimeManager.UnfreezeTime();
                    }
                    break;
                case LevelStates.Paused:
                    // Handle paused state
                    {
                        TimeManager.FreezeTime();
                    }
                    break;
                    case LevelStates.Resume:
                    // Handle resume state
                    {
                        TimeManager.UnfreezeTime();
                    }
                    break;
                case LevelStates.Completed:
                    // Handle started state
                    {
                        // Stop wave duration process
                        if (waveDurationCoroutine != null)
                        {
                            StopCoroutine(waveDurationCoroutine);
                            waveDurationCoroutine = null;
                        }

                        // Return all enemies to pool
                        PoolManager.Instance.ReturnAllEnemiesToPool();

                        // Complete the level and save score
                        ScoreManager.Instance.CompleteLevel();
                    }
                    break;
                case LevelStates.Failed:
                    // Handle failed state
                    {
                        // Finalize score (but don't save as completed)
                        ScoreManager.Instance.FinishLevel();

                        // Failed panel is shown in WaveInformationUI after countdown

                        ResetLevelSettings();
                    }
                    break;
                case LevelStates.Win:
                    // Handle win state
                    {
                        // Stop wave duration process
                        if (waveDurationCoroutine != null)
                        {
                            StopCoroutine(waveDurationCoroutine);
                            waveDurationCoroutine = null;
                        }

                        // Return all enemies to pool
                        PoolManager.Instance.ReturnAllEnemiesToPool();

                        // Finalize score and reset for next level
                        ScoreManager.Instance.FinishLevel();

                        Debug.Log("Game Won! All waves completed successfully!");

                        // Completed panel is shown in WaveInformationUI after countdown

                        ResetLevelSettings();
                    }
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// Reset wave settings to initial state
        /// </summary>
        private void ResetLevelSettings()
        {
            currentWaveIndex = -1;
            CurrentWave = null;

            // Stop wave duration process if running
            if (waveDurationCoroutine != null)
            {
                StopCoroutine(waveDurationCoroutine);
                waveDurationCoroutine = null;
            }

            // Stop all running batch coroutines
            foreach (var c in activeBatchCoroutines)
            {
                if (c != null)
                    StopCoroutine(c);
            }
            activeBatchCoroutines.Clear();

        }

        private void StartLevel()
        {
            currentWaveIndex = 0;

            if (LevelSettingsData == null || LevelSettingsData.Waves.Length == 0)
            {
                Debug.LogWarning("No level settings data found or no waves configured.");
                return;
            }
            StartWave(currentWaveIndex); // Start the first wave
        }

        private void StartWave(int waveNumber)
        {
            var uiManager = UIManager.Instance;
            var waveInfoUI = uiManager?.UserUIElements?.WaveInformationUI;

            waveInfoUI.OnInformationCountdownComplete += HandleInformationCountdownComplete;
            StartCoroutine(waveInfoUI.StartWaveCountdown());
        }

        private void HandleInformationCountdownComplete()
        {
            ChangeLevelStatus(LevelStates.Started);
            StartWaveLogic(currentWaveIndex);

            // Start wave duration countdown visualization
            var uiManager = UIManager.Instance;
            var waveInfoUI = uiManager?.UserUIElements?.WaveInformationUI;
            if (waveInfoUI != null)
            {
                StartCoroutine(waveInfoUI.WaveProcessCountdown());
            }

            UIManager.Instance.UserUIElements.WaveInformationUI.OnInformationCountdownComplete -= HandleInformationCountdownComplete;
        }

        private void StartWaveLogic(int waveNumber)
        {
            if (LevelSettingsData == null)
            {
                Debug.LogError("LevelSettingsData is not assigned.");
                return;
            }

            if (waveNumber < 0 || waveNumber >= LevelSettingsData.Waves.Length)
            {
                Debug.LogError($"Invalid wave index: {waveNumber}");
                return;
            }

            CurrentWave = LevelSettingsData.Waves[waveNumber];

            waveDurationCoroutine = StartCoroutine(WaveDurationProcess());
        }

        public void StartNextWave()
        {
            currentWaveIndex++;
            StartWave(currentWaveIndex); // Start the next wave
        }

        public void EndWave()
        {
            if (CurrentWave == null)
            {
                Debug.LogError("No wave is currently active.");
                return;
            }

            // Stop all running batch coroutines
            foreach (var c in activeBatchCoroutines)
            {
                if (c != null)
                    StopCoroutine(c);
            }
            activeBatchCoroutines.Clear();

            // Stop wave duration process if running
            if (waveDurationCoroutine != null)
            {
                StopCoroutine(waveDurationCoroutine);
                waveDurationCoroutine = null;
            }

            Debug.Log("Ending wave: " + CurrentWave.WaveNumber);

            // Check if there are more waves remaining
            bool hasMoreWaves = HasMoreWaves();

            ChangeLevelStatus(LevelStates.Completed);

            var uiManager = UIManager.Instance;
            var waveInfoUI = uiManager?.UserUIElements?.WaveInformationUI;

            if (hasMoreWaves)
            {
                // Start countdown then show next wave UI
                waveInfoUI.OnInformationCountdownComplete += HandleWaveEndedCountdownComplete;
                StartCoroutine(waveInfoUI.WaveEndedCountdown());
            }
            else
            {
                // All waves completed - change to Win state
                ChangeLevelStatus(LevelStates.Win);
            }
        }

        /// <summary>
        /// Check if there are more waves after the current one
        /// </summary>
        private bool HasMoreWaves()
        {
            if (LevelSettingsData == null || LevelSettingsData.Waves == null)
                return false;

            return currentWaveIndex + 1 < LevelSettingsData.Waves.Length;
        }

        private void HandleWaveEndedCountdownComplete()
        {
            // Unsubscribe from the event
            var uiManager = UIManager.Instance;
            var waveInfoUI = uiManager?.UserUIElements?.WaveInformationUI;
            if (waveInfoUI != null)
            {
                waveInfoUI.OnInformationCountdownComplete -= HandleWaveEndedCountdownComplete;
            }

            // Set to waiting for start and show next wave UI
            ChangeLevelStatus(LevelStates.WaitingForStart);

            // Show the next wave UI button for player to manually start next wave
            if (uiManager != null)
            {
                uiManager.ShowNextWaveUI(true);
            }
        }

        private IEnumerator WaveDurationProcess()
        {
            if (CurrentWave == null || CurrentWave.WaveConfigData == null)
            {
                Debug.LogError("ActiveWave or WaveEntityBatchConfigData is null.");
                yield break;
            }

            int remainingTime = CurrentWave.WaveDuration;
            HashSet<Batch> spawnedBatches = new HashSet<Batch>();

            while (remainingTime > 0 && (CurrentLevelStatus == LevelStates.Started || CurrentLevelStatus == LevelStates.Paused || CurrentLevelStatus == LevelStates.Resume))
            {
                // Only count down when not paused
                if (CurrentLevelStatus == LevelStates.Started || CurrentLevelStatus == LevelStates.Resume)
                {
                    foreach (var batch in CurrentWave.WaveConfigData.WaveBatchesList)
                    {
                        int elapsedTime = CurrentWave.WaveDuration - remainingTime;
                        if (elapsedTime >= batch.BatchSpawnDelay && !spawnedBatches.Contains(batch))
                        {
                            spawnedBatches.Add(batch);

                            var coroutine = StartCoroutine(SpawnBatchCoroutine(batch));
                            activeBatchCoroutines.Add(coroutine);
                        }
                    }

                    yield return new WaitForSeconds(1f);
                    remainingTime--;
                }
                else
                {
                    // Wait while paused (using unscaled time)
                    yield return null;
                }
            }


            // Return all enemies to pool when wave duration expires
            PoolManager.Instance.ReturnAllEnemiesToPool();

            Debug.Log("Wave finished");
            EndWave();
        }

        private IEnumerator SpawnBatchCoroutine(Batch batch)
        {
            if (EntitySpawner.Instance == null)
            {
                Debug.LogError("EntitySpawner.Instance not found in scene.");
                yield break;
            }

            var running = new List<Coroutine>();
            foreach (var cfg in batch.BatchItemsList)
            {
                for (int i = 0; i < cfg.Count; i++)
                {
                    Vector2 spawnPos = BoundaryManager.Instance.GetValidSpawnPoint();
                    EntitySpawner.Instance.SpawnEntity(cfg.EntityPrefab, spawnPos);
                }
            }
        }

        private void OnDestroy()
        {
            ChangeLevelStatus(LevelStates.NotActive);
        }


        [ContextMenu("Start Waves")]
        public void Test_StartWave()
        {
            StartLevel();
        }

        [ContextMenu("Start Next Wave")]
        public void Test_StartNextWave()
        {
            StartNextWave();
        }

        [ContextMenu("End Wave")]
        public void Test_EndWave()
        {
            EndWave();
        }

        /// <summary>
        /// Called when a character dies - checks if all board characters are dead
        /// </summary>
        public void OnCharacterDeath()
        {
            // Only check if we're currently in an active game state (Started or Resume)
            if (CurrentLevelStatus != LevelStates.Started && CurrentLevelStatus != LevelStates.Resume)
                return;

            CheckBoardCharactersStatus();
        }

        /// <summary>
        /// Check if all board characters are dead and change level to failed if true
        /// </summary>
        private void CheckBoardCharactersStatus()
        {
            // Get all board characters from the BoardCharacters parent
            var boardCharactersParent = GameObject.Find("CharacterParent/BoardCharacters");
            if (boardCharactersParent == null)
                return;

            var boardCharacters = boardCharactersParent.GetComponentsInChildren<Character>();

            // Check if there are any board characters and if all are dead
            if (boardCharacters.Length > 0)
            {
                bool allBoardCharactersDead = true;
                foreach (var character in boardCharacters)
                {
                    if (character != null && character.Death != null && !character.Death.IsDead)
                    {
                        allBoardCharactersDead = false;
                        break;
                    }
                }

                // If all board characters are dead, change level status to failed
                if (allBoardCharactersDead)
                {
                    Debug.Log("All board characters are dead! Level Failed.");

                    // Stop wave duration process
                    if (waveDurationCoroutine != null)
                    {
                        StopCoroutine(waveDurationCoroutine);
                        waveDurationCoroutine = null;
                    }

                    // Stop all running batch coroutines
                    foreach (var c in activeBatchCoroutines)
                    {
                        if (c != null)
                            StopCoroutine(c);
                    }
                    activeBatchCoroutines.Clear();

                    // Return all enemies to pool
                    // PoolManager.Instance.ReturnAllEnemiesToPool();

                    ChangeLevelStatus(LevelStates.Failed);
                }
            }
        }
    }

    public enum LevelStates
    {
        NotActive,
        Active,
        WaitingForStart,
        Started,
        Resume,
        Paused,
        Completed,
        Failed,
        Win
    }
}

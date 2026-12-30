using Powerfish.DataStoringSystem;
using Powerfish.MapManagement.Data;
using System;
using UnityEngine;

namespace Powerfish.GameManagement.ScoreManagement
{
    [DefaultExecutionOrder(-50)]
    public class ScoreManager : MonoBehaviour
    {
        public static ScoreManager Instance { get; private set; }

        [SerializeField, HideInInspector] private string currentLevelId;
        private ISaveDataService saveService;
        private ScoreData currentScoreData;
        private float levelStartTime;

        public event Action<ScoreData> OnScoreUpdated;
        public event Action<ScoreData> OnHighScoreAchieved;
        public event Action<ScoreData> OnLevelCompleted;

        public ScoreData CurrentScore => currentScoreData;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeService();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void InitializeService()
        {
            // Dependency Injection - can be easily changed to other save services
            saveService = new BinarySaveService();
        }

        public void InitializeLevel(string levelId)
        {
            currentLevelId = levelId;
            currentScoreData = saveService.LoadScoreData(levelId);

            currentScoreData.CurrentScore = 0;

            levelStartTime = Time.time;

            OnScoreUpdated?.Invoke(currentScoreData);
        }

        public void AddScore(int points)
        {
            if (currentScoreData != null)
            {
                currentScoreData.CurrentScore += points;
                OnScoreUpdated?.Invoke(currentScoreData);
            }
        }

        public void CompleteLevel()
        {
            if (currentScoreData != null)
            {
                currentScoreData.IsCompleted = true;
                float completionTime = Time.time - levelStartTime;

                bool isNewHighScore = currentScoreData.UpdateHighScore(
                    currentScoreData.CurrentScore,
                    completionTime
                );

                saveService.SaveScoreData(currentScoreData);

                // Don't reset current score here - it should persist across waves
                // Score will be reset when InitializeLevel is called for a new level

                OnLevelCompleted?.Invoke(currentScoreData);

                if (isNewHighScore)
                {
                    OnHighScoreAchieved?.Invoke(currentScoreData);
                }
            }
        }

        /// <summary>
        /// Complete the entire level and reset the current score
        /// Call this when the player wins/loses the entire level, not after individual waves
        /// </summary>
        public void FinishLevel()
        {
            if (currentScoreData != null)
            {
                currentScoreData.IsCompleted = true;
                float completionTime = Time.time - levelStartTime;

                bool isNewHighScore = currentScoreData.UpdateHighScore(
                    currentScoreData.CurrentScore,
                    completionTime
                );

                saveService.SaveScoreData(currentScoreData);

                // Reset score after finishing the entire level
                currentScoreData.CurrentScore = 0;

                OnLevelCompleted?.Invoke(currentScoreData);

                if (isNewHighScore)
                {
                    OnHighScoreAchieved?.Invoke(currentScoreData);
                }
            }
        }

        public ScoreData GetLevelScore(string levelId)
        {
            return saveService.LoadScoreData(levelId);
        }

        public ScoreCollection GetAllScores()
        {
            return saveService.LoadAllScores();
        }

        public void ResetCurrentScore()
        {
            if (currentScoreData != null)
            {
                currentScoreData.CurrentScore = 0;
                OnScoreUpdated?.Invoke(currentScoreData);
            }
        }

        public void ResetLevelData(string levelId)
        {
            var collection = saveService.LoadAllScores();
            var scoreData = collection.GetScore(levelId);
            if (scoreData != null)
            {
                collection.scores.Remove(scoreData);
                saveService.SaveAllScores(collection);
            }
        }

        [ContextMenu("Delete All Save Files")]
        public void DeleteAllSaveFiles()
        {
            if (saveService != null)
            {
                saveService.DeleteSaveFiles();
                Debug.Log("All save files deleted. Restarting level will create fresh save data.");
            }
        }
    }
}

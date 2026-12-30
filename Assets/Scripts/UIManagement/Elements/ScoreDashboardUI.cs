using Powerfish.GameManagement.ScoreManagement;
using Powerfish.MapManagement.Data;
using System;
using TMPro;
using UnityEngine;

namespace Powerfish.UIManagement.Elements
{
    // Refactored Score UI
    public class ScoreDashboardUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI HighScoreText;

        public event Action<int> OnScoreChanged;

        private void OnEnable()
        {
            // Subscribe to ScoreManager events
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.OnScoreUpdated += UpdateScore;
                ScoreManager.Instance.OnHighScoreAchieved += HandleHighScoreAchieved;
            }
        }

        private void OnDisable()
        {
            // Unsubscribe from ScoreManager events
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.OnScoreUpdated -= UpdateScore;
                ScoreManager.Instance.OnHighScoreAchieved -= HandleHighScoreAchieved;
            }
        }

        public void Initialize()
        {
            // Get initial score data from ScoreManager
            if (ScoreManager.Instance != null && ScoreManager.Instance.CurrentScore != null)
            {
                UpdateScore(ScoreManager.Instance.CurrentScore);
            }
            else
            {
                // Default display
                if (scoreText != null)
                    scoreText.text = $"<sprite name=\"KillIcon\"> {0}";
                if (HighScoreText != null)
                    HighScoreText.text = "Best: 0";
            }
        }

        public void UpdateScore(ScoreData scoreData)
        {
            if (scoreData != null)
            {
                if (scoreText != null)
                    scoreText.text = $"<sprite name=\"KillIcon\"> {scoreData.CurrentScore}";

                if (HighScoreText != null)
                    HighScoreText.text = $"Best: {scoreData.HighScore}";

                OnScoreChanged?.Invoke(scoreData.CurrentScore);
            }
        }

        private void HandleHighScoreAchieved(ScoreData scoreData)
        {
            // Optional: Add visual feedback for high score achievement
            // e.g., play animation, show particle effect, etc.
            Debug.Log($"New High Score: {scoreData.HighScore}!");
        }
    }
}

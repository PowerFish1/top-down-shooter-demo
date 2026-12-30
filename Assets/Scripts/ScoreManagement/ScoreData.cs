using System;
using UnityEngine;


namespace Powerfish.MapManagement.Data
{
    [System.Serializable]
    public class ScoreData
    {
        #region Parameters

        public string LevelId;
        public int CurrentScore;
        public int HighScore;
        public float CompletionTime;
        public DateTime CompletedAt;
        public bool IsCompleted;

        #endregion

        public ScoreData(string levelId)
        {
            this.LevelId = levelId;
            CurrentScore = 0;
            HighScore = 0;
            CompletionTime = 0f;
            IsCompleted = false;
            CompletedAt = DateTime.MinValue;
        }

        public bool UpdateHighScore(int newScore, float time)
        {
            if (newScore > HighScore)
            {
                HighScore = newScore;
                CompletionTime = time;
                CompletedAt = DateTime.Now;
                return true;
            }
            return false;
        }
    }
}

using Powerfish.MapManagement.Data;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Powerfish.DataStoringSystem
{
    [System.Serializable]
    public class ScoreCollection
    {
        public System.Collections.Generic.List<ScoreData> scores = new System.Collections.Generic.List<ScoreData>();

        public ScoreData GetOrCreateScore(string levelId)
        {
            var existingScore = scores.Find(s => s.LevelId == levelId);
            if (existingScore == null)
            {
                Debug.Log($"Creating new score data for level: {levelId}");
                existingScore = new ScoreData(levelId);
                scores.Add(existingScore);
            }

            return existingScore;
        }

        public bool HasLevel(string levelId)
        {
            return scores.Exists(s => s.LevelId == levelId);
        }

        public ScoreData GetScore(string levelId)
        {
            return scores.Find(s => s.LevelId == levelId);
        }
    }
}

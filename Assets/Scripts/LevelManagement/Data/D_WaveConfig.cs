using Powerfish.EntitySystem;
using System.Collections.Generic;
using UnityEngine;

namespace Powerfish.LevelManagement.Data
{
    [CreateAssetMenu(fileName = "D_WaveConfig", menuName = "Data/Level Data/Wave Config Data")]
    public class D_WaveConfig : ScriptableObject
    {
        public List<Batch> WaveBatchesList;
    }

    [System.Serializable]
    public class Batch
    {
        public List<BatchItem> BatchItemsList;
        public float BatchSpawnDelay;
    }

    [System.Serializable]
    public class BatchItem
    {
        public Entity EntityPrefab;
        public int Count;
    }
}
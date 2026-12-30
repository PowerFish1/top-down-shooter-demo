using UnityEngine;

namespace Powerfish.LevelManagement.Data
{
    [CreateAssetMenu(fileName = "D_LevelSettings", menuName = "Data/Level Data/Level Settings Data")]
    public class D_LevelSettings : ScriptableObject
    {
        [field: Header("Level Info")]
        [field: SerializeField] public string LevelName { get; private set; }

        [Header("Waves")]
        [SerializeField] private Wave[] waves;
        public Wave[] Waves
        {
            get => waves;
            set => waves = value;
        }
    }

    [System.Serializable]
    public class Wave
    {
        public D_WaveConfig WaveConfigData;
        public WaveType WaveType;
        public int WaveNumber;
        public int WaveDuration; // in seconds
    }

    public enum WaveType
    {
        None,
        Standard,
        Special,
        Boss
    }
}

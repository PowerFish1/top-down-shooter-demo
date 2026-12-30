using Powerfish.MapManagement.Data;
using Powerfish.SpawnerSystem.Data;
using System.Collections.Generic;
using UnityEngine;

namespace Powerfish.GameManagement.Data
{
    /// <summary>
    /// This class is used to configure the level settings for a related level, including the object pool configuration, sample requirements, and level completion criteria.
    /// </summary>
    [CreateAssetMenu(fileName = "D_GameSettings", menuName = "Data/Game Data/Game Settings Data")]
    public class D_GameSettings : ScriptableObject
    {
        [Header("Map Boundary Settings")]
        public D_MapBoundarySettings MapBoundarySettings;

        [Header("Spawners")]
        public List<D_Spawner> LevelSpawners;

        [Header("Level Settings")]
        public LevelManagement.Data.D_LevelSettings LevelSettings;
    }
}

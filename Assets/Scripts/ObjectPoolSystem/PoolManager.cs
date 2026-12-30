using Powerfish.GameManagement.Placement;
using Powerfish.LevelManagement;
using UnityEngine;

namespace Powerfish.ObjectPoolSystem
{
    public class PoolManager : MonoBehaviour
    {
        public static PoolManager Instance { get; private set; }
        public ObjectPools MainPools { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            MainPools = new ObjectPools();
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            LevelManager.Instance.OnLevelStatusChanged += HandleLevelStatusChanged;
        }

        private void HandleLevelStatusChanged(LevelStates status)
        {
            if (status == LevelStates.WaitingForStart)
            {
                ReturnAndReinitializeBoardCharacters();
            }
            else if (status == LevelStates.NotActive)
            {
                ClearAllPools();
            }
        }


        /// <summary>
        /// Return all enemies from EnemyParent to their pools
        /// </summary>
        public void ReturnAllEnemiesToPool()
        {
            Transform enemyParent = SpawnerSystem.EntitySpawner.Instance.SpawnParent;

            // Get all child GameObjects and return them via ObjectPoolItem interface
            for (int i = enemyParent.childCount - 1; i >= 0; i--)
            {
                Transform child = enemyParent.GetChild(i);
                GameObject enemyObject = child.gameObject;

                if (enemyObject.activeInHierarchy)
                {
                    // Try to get IObjectPoolItem component and use ReturnItem
                    ObjectPoolItem poolItem = enemyObject.GetComponent<ObjectPoolItem>();
                    if (poolItem != null)
                    {
                        poolItem.ReturnItem();
                    }
                    else
                    {
                        Debug.LogWarning($"PoolManager: Enemy {enemyObject.name} doesn't implement IObjectPoolItem interface.");
                    }
                }
            }
        }

        /// <summary>
        /// Reinitialize all board characters for the next wave
        /// </summary>
        public void ReturnAndReinitializeBoardCharacters()
        {
            // Use pre-managed list from PlacementController instead of GetComponentsInChildren
            var boardCharacters = PlacementController.Instance.BoardCharactersList;

            // Reinitialize all board characters
            foreach (var character in boardCharacters)
            {
                if (!character.gameObject.activeInHierarchy)
                {
                    character.gameObject.SetActive(true);
                }

                character.Initialize();
            }
        }

        /// <summary>
        /// Destroy all the pools helper method
        /// </summary>
        public void ClearAllPools()
        {
            MainPools.Release();
        }
    }
}
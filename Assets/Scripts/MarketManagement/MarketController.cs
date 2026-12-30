using Powerfish.EntitySystem._Player;
using Powerfish.EntitySystem.Character.Data;
using Powerfish.GameManagement.CharacterSelection.Data;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Powerfish.MarketManagement
{
    public class MarketController : MonoBehaviour
    {
        public static MarketController Instance;

        [Header("Market Configuration")]
        [SerializeField] private D_CharacterRegistry characterRegistry;

        [Header("Pool Settings")]
        public readonly Dictionary<CharacterRarity, int> poolSizes = new Dictionary<CharacterRarity, int>
        {
            { CharacterRarity.Common, 34 },
            { CharacterRarity.Rare, 20 },
            { CharacterRarity.Epic, 10 },
            { CharacterRarity.Legendary, 5 }
        };

        private const int MARKET_ITEM_LENGTH = 5;
        private const int REFRESH_COST = 2;
        // XP required to reach each level from the previous level
        public readonly int[][] rollingCharacterProbablities = new int[][]
{
    new int[] {100, 0, 0, 0, 0}, // LV.1
    new int[] {100, 0, 0, 0, 0}, // LV.2
    new int[] {75, 25, 0, 0, 0}, // LV.3
    new int[] {55, 30, 0, 0, 0}, // LV.4
    new int[] {45, 33, 20, 2, 0}, // LV.5
    new int[] {30, 40, 25, 5, 0}, // LV.6
    new int[] {19, 30, 35, 10, 1}, // LV.7
    new int[] {18, 25, 32, 22, 3}, // LV.8
    new int[] {10, 20, 25, 35, 10}, // LV.9 
    new int[] {5, 10, 20, 40, 25}, // LV.10
    new int[] {1, 2, 12, 50, 35} // LV.11+
};

        // Character pools by rarity
        private HashSet<D_Character> allCommonCharacters;
        private HashSet<D_Character> allRareCharacters;
        private HashSet<D_Character> allEpicCharacters;
        private HashSet<D_Character> allLegendaryCharacters;

        // Current market characters (limited pools)
        private Dictionary<D_Character, int> commonCharactersPool;
        private Dictionary<D_Character, int> rareCharactersPool;
        private Dictionary<D_Character, int> epicCharactersPool;
        private Dictionary<D_Character, int> legendaryCharactersPool;

        // Properties for accessing pools
        public IReadOnlyCollection<D_Character> CommonCharacters => commonCharactersPool.Keys;
        public IReadOnlyCollection<D_Character> RareCharacters => rareCharactersPool.Keys;
        public IReadOnlyCollection<D_Character> EpicCharacters => epicCharactersPool.Keys;
        public IReadOnlyCollection<D_Character> LegendaryCharacters => legendaryCharactersPool.Keys;

        public event System.Action OnMarketRefreshed;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void Start()
        {
            InitializeCharacterPools();
        }

        /// <summary>
        /// Initialize character pools from the character registry
        /// </summary>
        private void InitializeCharacterPools()
        {
            if (characterRegistry == null)
            {
                Debug.LogError("MarketManager: CharacterRegistry is not assigned!");
                return;
            }

            // Get all characters by rarity from registry
            allCommonCharacters = new HashSet<D_Character>(characterRegistry.GetCommonCharacters());
            allRareCharacters = new HashSet<D_Character>(characterRegistry.GetRareCharacters());
            allEpicCharacters = new HashSet<D_Character>(characterRegistry.GetEpicCharacters());
            allLegendaryCharacters = new HashSet<D_Character>(characterRegistry.GetLegendaryCharacters());

            // Initialize market pools
            InitializeMarketPool();
        }


        /// <summary>
        /// Initialize market pools with all characters and their pool sizes
        /// </summary>
        private void InitializeMarketPool()
        {
            commonCharactersPool = new Dictionary<D_Character, int>();
            rareCharactersPool = new Dictionary<D_Character, int>();
            epicCharactersPool = new Dictionary<D_Character, int>();
            legendaryCharactersPool = new Dictionary<D_Character, int>();

            // Add all characters with their respective pool sizes
            foreach (var character in allCommonCharacters)
                commonCharactersPool[character] = poolSizes[CharacterRarity.Common];

            foreach (var character in allRareCharacters)
                rareCharactersPool[character] = poolSizes[CharacterRarity.Rare];

            foreach (var character in allEpicCharacters)
                epicCharactersPool[character] = poolSizes[CharacterRarity.Epic];

            foreach (var character in allLegendaryCharacters)
                legendaryCharactersPool[character] = poolSizes[CharacterRarity.Legendary];
        }


        /// <summary>
        /// Refresh the market pools (regenerate limited selections)
        /// </summary>
        public void RefreshMarketPools()
        {
            InitializeMarketPool();
            Debug.Log("MarketManager: Market pools refreshed");
        }


        /// <summary>
        /// Get all characters currently available in the market
        /// </summary>
        public List<D_Character> GetAllMarketCharacters()
        {
            var allMarketCharacters = new List<D_Character>();

            allMarketCharacters.AddRange(commonCharactersPool.Keys);
            allMarketCharacters.AddRange(rareCharactersPool.Keys);
            allMarketCharacters.AddRange(epicCharactersPool.Keys);
            allMarketCharacters.AddRange(legendaryCharactersPool.Keys);

            return allMarketCharacters;
        }


        /// <summary>
        /// Get characters by rarity from the current market
        /// </summary>
        public List<D_Character> GetMarketCharactersByRarity(CharacterRarity rarity)
        {
            return rarity switch
            {
                CharacterRarity.Common => commonCharactersPool.Keys.ToList(),
                CharacterRarity.Rare => rareCharactersPool.Keys.ToList(),
                CharacterRarity.Epic => epicCharactersPool.Keys.ToList(),
                CharacterRarity.Legendary => legendaryCharactersPool.Keys.ToList(),
                _ => new List<D_Character>()
            };
        }


        /// <summary>
        /// Refresh market page with characters based on player level and rolling probabilities
        /// </summary>
        /// <param name="free">If true, refresh without gold cost</param>
        /// <returns>Array of D_Character with length MARKET_ITEM_LENGTH</returns>
        public D_Character[] RefreshMarket(bool free = false)
        {
            if (_Player.Instance == null)
            {
                Debug.LogError("MarketManager: Player instance not found!");
                return new D_Character[MARKET_ITEM_LENGTH];
            }

            if (!free)
            {
                if (_Player.Instance.TotalGold < REFRESH_COST)
                {
                    Debug.LogWarning("MarketManager: Not enough gold to refresh market!");
                    return new D_Character[MARKET_ITEM_LENGTH];
                }

                _Player.Instance.TotalGold -= REFRESH_COST;
            }

            int playerLevel = _Player.Instance.Level;
            D_Character[] marketPage = new D_Character[MARKET_ITEM_LENGTH];

            // Get probability array for current player level
            int[] probabilities = GetProbabilitiesForLevel(playerLevel);

            // First determine rarity for each of the 5 slots
            CharacterRarity[] rarities = new CharacterRarity[MARKET_ITEM_LENGTH];
            for (int i = 0; i < MARKET_ITEM_LENGTH; i++)
            {
                rarities[i] = SelectRarityBasedOnProbability(probabilities);
            }

            // For each slot, select character using cumulative weight system
            for (int i = 0; i < MARKET_ITEM_LENGTH; i++)
            {
                D_Character selectedCharacter = GetRandomCharacterFromRarityWithCumulativeWeight(rarities[i]);
                marketPage[i] = selectedCharacter;
            }

            OnMarketRefreshed?.Invoke();

            return marketPage;
        }


        /// <summary>
        /// Get probability array for the given player level
        /// </summary>
        private int[] GetProbabilitiesForLevel(int level)
        {
            // Clamp level to valid range
            int arrayIndex = Mathf.Clamp(level - 1, 0, rollingCharacterProbablities.Length - 1);

            // If level is higher than our max defined level, use the last probability set
            if (level > rollingCharacterProbablities.Length)
            {
                arrayIndex = rollingCharacterProbablities.Length - 1;
            }

            return rollingCharacterProbablities[arrayIndex];
        }


        /// <summary>
        /// Select character rarity based on probability weights
        /// </summary>
        private CharacterRarity SelectRarityBasedOnProbability(int[] probabilities)
        {
            int totalWeight = probabilities.Sum();
            int randomValue = Random.Range(0, totalWeight);
            int currentWeight = 0;

            for (int i = 0; i < probabilities.Length; i++)
            {
                currentWeight += probabilities[i];
                if (randomValue < currentWeight)
                {
                    return (CharacterRarity)(i + 1); // +1 because enum starts at 1
                }
            }

            // Fallback to Common if something goes wrong
            return CharacterRarity.Common;
        }


        /// <summary>
        /// Get a random character from the specified rarity pool
        /// </summary>
        private D_Character GetRandomCharacterFromRarity(CharacterRarity rarity)
        {
            List<D_Character> availableCharacters = GetMarketCharactersByRarity(rarity);

            if (availableCharacters == null || availableCharacters.Count == 0)
            {
                Debug.LogWarning($"MarketManager: No characters available for rarity {rarity}. Falling back to Common.");
                availableCharacters = GetMarketCharactersByRarity(CharacterRarity.Common);

                if (availableCharacters == null || availableCharacters.Count == 0)
                {
                    Debug.LogError("MarketManager: No Common characters available either!");
                    return null;
                }
            }

            int randomIndex = Random.Range(0, availableCharacters.Count);
            return availableCharacters[randomIndex];
        }


        /// <summary>
        /// Get a random character from the specified rarity pool using cumulative weight system
        /// </summary>
        private D_Character GetRandomCharacterFromRarityWithCumulativeWeight(CharacterRarity rarity)
        {
            Dictionary<D_Character, int> rarityPool = GetDictionaryByRarity(rarity);

            if (rarityPool == null || rarityPool.Count == 0)
            {
                Debug.LogWarning($"MarketManager: No characters available for rarity {rarity}. Falling back to Common.");
                rarityPool = GetDictionaryByRarity(CharacterRarity.Common);

                if (rarityPool == null || rarityPool.Count == 0)
                {
                    Debug.LogError("MarketManager: No Common characters available either!");
                    return null;
                }
            }

            // Filter out characters with count <= 0
            var availableCharacters = rarityPool.Where(kvp => kvp.Value > 0).ToList();
            if (availableCharacters.Count == 0)
            {
                Debug.LogError($"MarketManager: No characters with available count for rarity {rarity}!");
                return null;
            }

            // Calculate total pool size from available characters
            int totalPoolSize = availableCharacters.Sum(kvp => kvp.Value);
            if (totalPoolSize <= 0)
            {
                Debug.LogError($"MarketManager: Total pool size is 0 for rarity {rarity}!");
                return availableCharacters[0].Key;
            }

            // Get random number within total pool size
            int randomValue = Random.Range(0, totalPoolSize);
            int currentWeight = 0;

            // Find the character based on cumulative weight
            foreach (var kvp in availableCharacters)
            {
                currentWeight += kvp.Value;
                if (randomValue < currentWeight)
                {
                    // Decrease the count for the selected character
                    // rarityPool[kvp.Key]--;
                    return kvp.Key;
                }
            }

            // Fallback - should never reach here
            var fallbackCharacter = availableCharacters[0];
            rarityPool[fallbackCharacter.Key]--;
            return fallbackCharacter.Key;
        }


        /// <summary>
        /// Get the dictionary pool for the specified rarity
        /// </summary>
        private Dictionary<D_Character, int> GetDictionaryByRarity(CharacterRarity rarity)
        {
            return rarity switch
            {
                CharacterRarity.Common => commonCharactersPool,
                CharacterRarity.Rare => rareCharactersPool,
                CharacterRarity.Epic => epicCharactersPool,
                CharacterRarity.Legendary => legendaryCharactersPool,
                _ => commonCharactersPool
            };
        }


        /// <summary>
        /// Fill a market pool with random characters from the source pool
        /// </summary>
        private void FillMarketPool(HashSet<D_Character> sourcePool, Dictionary<D_Character, int> marketPool, int targetSize)
        {
            if (sourcePool == null || sourcePool.Count == 0)
            {
                Debug.LogWarning($"MarketManager: Source pool is empty or null");
                return;
            }

            // Create a shuffled copy of the source pool
            var shuffledSource = sourcePool.OrderBy(x => Random.Range(0f, 1f)).ToList();

            // Add characters up to target size (or until source is exhausted)
            int charactersToAdd = Mathf.Min(targetSize, shuffledSource.Count);

            for (int i = 0; i < charactersToAdd; i++)
            {
                marketPool[shuffledSource[i]] = targetSize;
            }

            if (shuffledSource.Count < targetSize)
            {
                Debug.LogWarning($"MarketManager: Not enough characters in source pool. Requested: {targetSize}, Available: {shuffledSource.Count}");
            }
        }
    }
}

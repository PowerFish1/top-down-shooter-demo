using Powerfish.EntitySystem.Character;
using Powerfish.EntitySystem.Character.Data;
using Powerfish.LevelManagement;
using Powerfish.MergeSystem;
using System;
using UnityEngine;

namespace Powerfish.CoreSystem.CoreComponents
{
    /// <summary>
    /// Core component that handles character merge registration and layer tracking
    /// Replaces MergeableCharacter, MergeGroup, and CharacterLayerChanger functionality
    /// </summary>
    public class MergeRegistrar : CoreComponent
    {
        [Header("Merge Properties")]
        [SerializeField] private int starLevel = 1;
        [SerializeField] private BoardState currentLayer = BoardState.Board;
        [SerializeField] private bool canMergeable = true;

        // Events
        public event Action<MergeRegistrar> OnStarLevelChanged;
        public event Action<MergeRegistrar, BoardState, BoardState> OnLayerChanged;

        public int StarLevel
        {
            get => starLevel;
            private set
            {
                if (starLevel != value)
                {
                    starLevel = value;
                    OnStarLevelChanged?.Invoke(this);
                }
            }
        }

        public BoardState CurrentLayer
        {
            get => currentLayer;
            set
            {
                if (currentLayer != value)
                {
                    var previousLayer = currentLayer;
                    currentLayer = value;
                    OnLayerChanged?.Invoke(this, previousLayer, currentLayer);
                }
            }
        }

        public bool CanMergeable
        {
            get => canMergeable;
            set => canMergeable = value;
        }

        public Character Character { get; private set; }
        public D_Character CharacterData => Character?.EntityData;

        protected override void Awake()
        {
            base.Awake();

            // Get character component from the entity
            Character = Core.Root.GetComponent<Character>();

            if (Character == null)
            {
                Debug.LogError($"MergeRegistrar on {Core.Root.name} requires a Character component!");
            }
        }

        public override void Initialize()
        {
            base.Initialize();

            // Register with merge controller
            MergeController.Instance.RegisterCharacter(this);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            // Unregister from merge controller
            MergeController.Instance.UnregisterCharacter(this);
        }

        /// <summary>
        /// Increase the star level of this character (used after successful merge)
        /// </summary>
        public void IncreaseStarLevel()
        {
            StarLevel++;
        }

        /// <summary>
        /// Set the star level directly (for initialization)
        /// </summary>
        public void SetStarLevel(int level)
        {
            StarLevel = Mathf.Max(1, level);
        }

        /// <summary>
        /// Check if this character can merge with another
        /// </summary>
        public bool CanMergeWith(MergeRegistrar other)
        {
            if (other == null || other == this)
                return false;

            // Check if both characters are mergeable
            if (!CanMergeable || !other.CanMergeable)
                return false;

            // Must be active and have valid character data
            if (!Core.Root.activeInHierarchy || !other.Core.Root.activeInHierarchy)
                return false;

            // Check level state restrictions
            if (LevelManager.Instance != null)
            {
                LevelStates currentLevelState = LevelManager.Instance.CurrentLevelStatus;

                // During wave (Started), board characters cannot merge at all
                if (currentLevelState == LevelStates.Started || currentLevelState == LevelStates.Resume)
                {
                    // If either character is on board, prevent merging
                    if (CurrentLayer == BoardState.Board || other.CurrentLayer == BoardState.Board)
                    {
                        return false;
                    }
                }
                // During preparation (WaitingForStart), all merges are allowed (no additional restrictions)
            }

            // Same character type and star level
            if (CharacterData != null && other.CharacterData != null)
            {
                return CharacterData == other.CharacterData && StarLevel == other.StarLevel;
            }

            return false;
        }

        /// <summary>
        /// Change the layer of this character (replaces CharacterLayerChanger functionality)
        /// </summary>
        public void ChangeLayer(BoardState newLayer)
        {
            CurrentLayer = newLayer;
        }

        /// <summary>
        /// Get merge priority (Board has priority over Bench)
        /// </summary>
        public int GetMergePriority()
        {
            return CurrentLayer == BoardState.Board ? 1000 : 0;
        }

        /// <summary>
        /// Debug info for the character
        /// </summary>
        public override string ToString()
        {
            string characterName = CharacterData?.CharacterName ?? "Unknown";
            return $"{characterName} (Star: {StarLevel}, Layer: {CurrentLayer})";
        }

        #region Layer Change Zones (replaces CharacterLayerChanger trigger functionality)

        /// <summary>
        /// Use this method in trigger zones to change character layers
        /// </summary>
        public static bool TryChangeCharacterLayer(GameObject characterObject, BoardState targetLayer)
        {
            if (characterObject == null)
                return false;

            var character = characterObject.GetComponent<Character>();
            if (character == null)
                return false;

            var mergeRegistrar = character.Core.GetCoreComponent<MergeRegistrar>();
            if (mergeRegistrar == null)
                return false;

            var previousLayer = mergeRegistrar.CurrentLayer;
            mergeRegistrar.CurrentLayer = targetLayer;

            Debug.Log($"Changed {character.name} from {previousLayer} to {targetLayer}");
            return true;
        }

        #endregion
    }

    /// <summary>
    /// Defines the layer/zone where a character is placed for merge logic
    /// </summary>
    public enum BoardState
    {
        Bench,    // Characters on the bench (safe zone, not in combat)
        Board,    // Characters on the board (active in combat)
        Dragging  // Characters being dragged (transitional state)
    }
}
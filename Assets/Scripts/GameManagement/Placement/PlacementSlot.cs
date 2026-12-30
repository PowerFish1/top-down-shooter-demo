using Powerfish.CoreSystem.CoreComponents;
using Powerfish.LevelManagement;
using System;
using UnityEngine;

namespace Powerfish.GameManagement.Placement
{
    public class PlacementSlot : MonoBehaviour
    {
        [field: SerializeField] public PlacementState CurrentState { get; private set; } = PlacementState.Empty;
        [field: SerializeField] public Placeable CurrentPlaceable { get; private set; }
        [field: SerializeField] public SlotType SlotType { get; private set; }

        // Events to notify PlacementController about board character changes
        public System.Action<Placeable, PlacementSlot> OnBoardCharacterAdded;
        public System.Action<Placeable, PlacementSlot> OnBoardCharacterRemoved;

        private void Awake()
        {
            LevelManagement.LevelManager.Instance.OnLevelStatusChanged += HandleLevelStatusChanged;
        }

        private void HandleLevelStatusChanged(LevelStates status)
        {
            if (status == LevelStates.Started)
            {
                if (CurrentPlaceable != null && SlotType == SlotType.Board)
                {
                    CurrentPlaceable.SetPlaceable(false);
                }
                else if (CurrentPlaceable != null && SlotType == SlotType.Bench)
                {
                    CurrentPlaceable.SetPlaceable(true);
                }
            }
            else if (status == LevelStates.WaitingForStart)
            {
                if (CurrentPlaceable != null)
                {
                    CurrentPlaceable.SetPlaceable(true);
                }
            }
        }

        public Vector2 Position => transform.position;

        public bool TryPlaceObject(Placeable placeable)
        {
            if (CurrentState == PlacementState.Filled)
                return false;

            // Check placement restrictions based on current level state and slot type
            if (!CanPlaceInSlot(placeable))
                return false;

            CurrentPlaceable = placeable;
            CurrentState = PlacementState.Filled;

            // Snap the object to this slot's position
            placeable.Core.Root.transform.position = Position;

            // Update character layer based on slot type
            UpdateCharacterLayer(placeable);

            // Notify ClassHolder about placement change
            var classHolder = placeable.Core.GetCoreComponent<CoreSystem.CoreComponents.ClassHolder>();
            classHolder?.OnPlacementChanged();

            // Notify controller if this is a board slot
            if (SlotType == SlotType.Board)
            {
                OnBoardCharacterAdded?.Invoke(placeable, this);
            }

            return true;
        }

        private bool CanPlaceInSlot(Placeable placeable)
        {
            // Get current level state
            LevelStates currentLevelState = LevelManager.Instance.CurrentLevelStatus;

            // ALWAYS check board character limit for board slots (regardless of state)
            if (SlotType == SlotType.Board)
            {
                // Check if placing this character would exceed the board limit
                if (!PlacementController.Instance.CanAddCharacterToBoard())
                {
                    return false; // Cannot exceed board character limit
                }
            }

            // During wave (when level is started), restrict board placement if there's already a placeable
            if (currentLevelState == LevelStates.Started || currentLevelState == LevelStates.Resume)
            {
                if (SlotType == SlotType.Board && CurrentPlaceable != null)
                {
                    return false; // Cannot place on board slots when wave is active and slot is occupied
                }
                // Bench slots remain placeable during waves
                return true;
            }

            // During preparation phase, bench slots and board slots are available (subject to limit check above)
            return true;
        }

        public Placeable SwapObject(Placeable newPlaceable)
        {
            // Check if swapping is allowed based on slot type and level state
            LevelStates currentLevelState = LevelManager.Instance.CurrentLevelStatus;

            // During wave, prevent swapping items from bench to board
            if ((currentLevelState == LevelStates.Started || currentLevelState == LevelStates.Resume) && SlotType == SlotType.Board)
            {
                return null; // Cannot swap onto board slots during wave
            }

            Placeable previousPlaceable = CurrentPlaceable;

            // Handle board slot events for swapping
            if (SlotType == SlotType.Board)
            {
                // Remove old character
                if (previousPlaceable != null)
                {
                    OnBoardCharacterRemoved?.Invoke(previousPlaceable, this);
                }
                // Add new character
                OnBoardCharacterAdded?.Invoke(newPlaceable, this);
            }

            CurrentPlaceable = newPlaceable;
            CurrentState = PlacementState.Filled;

            // Snap the new object to this slot's position
            newPlaceable.Core.Root.transform.position = Position;

            // Update character layer for the new placeable
            UpdateCharacterLayer(newPlaceable);

            // Notify ClassHolders about placement changes
            var newClassHolder = newPlaceable.Core.GetCoreComponent<CoreSystem.CoreComponents.ClassHolder>();
            newClassHolder?.OnPlacementChanged();

            if (previousPlaceable != null)
            {
                var prevClassHolder = previousPlaceable.Core.GetCoreComponent<CoreSystem.CoreComponents.ClassHolder>();
                prevClassHolder?.OnPlacementChanged();
            }

            return previousPlaceable;
        }

        public void ClearSlot()
        {
            var previousPlaceable = CurrentPlaceable;

            // Notify controller if removing from board slot
            if (SlotType == SlotType.Board && CurrentPlaceable != null)
            {
                OnBoardCharacterRemoved?.Invoke(CurrentPlaceable, this);
            }

            CurrentPlaceable = null;
            CurrentState = PlacementState.Empty;

            // Notify ClassHolder about placement change after clearing
            if (previousPlaceable != null)
            {
                var classHolder = previousPlaceable.Core.GetCoreComponent<CoreSystem.CoreComponents.ClassHolder>();
                classHolder?.OnPlacementChanged();
            }
        }

        public bool IsOccupiedBy(Placeable placeable)
        {
            return CurrentPlaceable == placeable;
        }

        public void SetSlotType(SlotType slotType)
        {
            SlotType = slotType;
        }

        /// <summary>
        /// Updates the character's layer and tag based on the slot type (Board vs Bench)
        /// </summary>
        private void UpdateCharacterLayer(Placeable placeable)
        {
            if (placeable == null) return;

            // Get the entity component to access character data
            var entity = placeable.Core.Root.GetComponent<Powerfish.EntitySystem.Entity>();
            if (entity?.EntityData is Powerfish.EntitySystem.Character.Data.D_Character characterData)
            {
                GameObject characterObject = placeable.Core.Root.gameObject;

                if (SlotType == SlotType.Bench)
                {
                    // Set to bench layer and tag
                    int benchLayer = GetLayerFromMask(characterData.BenchedCharacterLayer);
                    if (benchLayer != -1)
                    {
                        characterObject.layer = benchLayer;
                    }
                    characterObject.tag = "BenchedCharacter";
                }
                else if (SlotType == SlotType.Board)
                {
                    // Set to character layer and tag
                    int characterLayer = GetLayerFromMask(characterData.CharacterLayerMask);
                    if (characterLayer != -1)
                    {
                        characterObject.layer = characterLayer;
                    }
                    characterObject.tag = "Character";
                }
            }
        }

        /// <summary>
        /// Helper method to get the layer index from a LayerMask
        /// </summary>
        private int GetLayerFromMask(LayerMask layerMask)
        {
            int layerValue = layerMask.value;
            if (layerValue == 0) return -1;

            // Find the first set bit (layer index)
            for (int i = 0; i < 32; i++)
            {
                if ((layerValue & (1 << i)) != 0)
                {
                    return i;
                }
            }
            return -1;
        }

        private void OnDestroy()
        {
            LevelManagement.LevelManager.Instance.OnLevelStatusChanged -= HandleLevelStatusChanged;
        }
    }

    public enum PlacementState
    {
        Empty,
        Filled,
    }

    public enum SlotType
    {
        Board,
        Bench
    }
}
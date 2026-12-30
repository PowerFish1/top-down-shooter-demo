using Powerfish.ClassSystem;
using Powerfish.ClassSystem.Effects;
using Powerfish.EntitySystem.Character.Data;
using Powerfish.GameManagement.Placement;
using System.Collections.Generic;
using UnityEngine;

namespace Powerfish.CoreSystem.CoreComponents
{
    public class ClassHolder : CoreComponent
    {
        [field: SerializeField] public List<D_ClassEffect> ClassesList { get; set; } = new List<D_ClassEffect>();

        private bool isRegisteredWithTracker = false;
        private Placeable placeable;

        public Powerfish.EntitySystem.Character.Character Character { get; private set; }

        protected override void OnEnable()
        {
            base.OnEnable();

            // Get the character component
            Character = Core.Root.GetComponent<Powerfish.EntitySystem.Character.Character>();

            // Get the placeable component
            placeable = Core.GetCoreComponent<Placeable>();

            // Apply classes from character data
            ApplyInitialClasses();

            // Check if we should register based on current placement
            CheckAndUpdateTrackerRegistration();

            // Initialize all ClassEffectComponents with current counts AFTER registration
            // This ensures they get the correct counts including this character
            InitializeAllClassEffectComponents();
        }


        /// <summary>
        /// Checks current placement and registers/unregisters with ClassTracker accordingly.
        /// Only characters on board slots should contribute to class synergies.
        /// </summary>
        private void CheckAndUpdateTrackerRegistration()
        {
            bool shouldBeRegistered = IsOnBoardSlot();

            if (shouldBeRegistered && !isRegisteredWithTracker)
            {
                ClassTracker.Instance.RegisterClassHolder(this);
                isRegisteredWithTracker = true;
            }
            else if (!shouldBeRegistered && isRegisteredWithTracker)
            {
                ClassTracker.Instance.UnregisterClassHolder(this);
                isRegisteredWithTracker = false;
            }
        }

        /// <summary>
        /// Determines if this character is currently placed on a board slot (not bench).
        /// </summary>
        private bool IsOnBoardSlot()
        {
            if (placeable == null || PlacementController.Instance == null)
                return false;

            var currentSlot = PlacementController.Instance.GetSlotOccupiedBy(placeable);
            return currentSlot != null && currentSlot.SlotType == SlotType.Board;
        }

        /// <summary>
        /// Public method for ClassEffect to check if this character is on the board.
        /// </summary>
        public bool IsCharacterOnBoard()
        {
            return IsOnBoardSlot();
        }

        /// <summary>
        /// Called by PlacementSlot when this character is placed/moved.
        /// Updates tracker registration based on new slot type.
        /// </summary>
        public void OnPlacementChanged()
        {
            CheckAndUpdateTrackerRegistration();

            // Always reinitialize effects to apply or remove based on new placement
            // This will check IsCharacterOnBoard() and apply/remove effects accordingly
            // Only start coroutine if the GameObject is still active (not being returned to pool)
            if (gameObject.activeInHierarchy)
            {
                StartCoroutine(DelayedInitializeEffects());
            }
        }

        /// <summary>
        /// Initializes all <see cref="ClassEffect"/> instances attached to the current object.
        /// </summary>
        /// <remarks>This method retrieves all components of type <see cref="ClassEffect"/> from
        /// the current object and initializes each one using its current count. It is typically called to ensure that
        /// all class effect components are properly set up before use.</remarks>
        private void InitializeAllClassEffectComponents()
        {
            if (!isRegisteredWithTracker)
                return; // Only initialize if registered with tracker
            // Use a coroutine to delay initialization to ensure all class counts are updated
            StartCoroutine(DelayedInitializeEffects());
        }

        private System.Collections.IEnumerator DelayedInitializeEffects()
        {
            // Wait one frame to ensure all class counts are properly updated
            yield return null;

            var components = GetComponents<ClassEffect>();
            foreach (var component in components)
            {
                component.InitializeWithCurrentCount();
            }
        }


        /// <summary>
        /// Adds Character's classes to the Classes list from character data if available.
        /// This only adds to the local list and creates components - does NOT notify tracker.
        /// </summary>
        private void ApplyInitialClasses()
        {
            // Try to get character data from parent entity
            var entity = base.Core.Root.GetComponent<Powerfish.EntitySystem.Entity>();
            if (entity?.EntityData is D_Character characterData)
            {
                foreach (var classData in characterData.CharacterClasses)
                {
                    AddClassInternal(classData); // Use internal method that doesn't notify tracker
                }
            }
        }


        /// <summary>
        /// Internal method to add a class without notifying tracker
        /// </summary>
        private void AddClassInternal(D_ClassEffect classData)
        {
            if (!ClassesList.Contains(classData))
            {
                ClassesList.Add(classData);
                AddClassEffectComponents(classData);
            }
        }

        /// <summary>
        /// Removes a class from the Classes list and removes its effects.
        /// </summary>
        public void RemoveClass(D_ClassEffect classData)
        {
            if (ClassesList.Remove(classData))
            {
                RemoveClassEffectComponents(classData);
                ClassTracker.Instance.NotifyClassRemoved(classData, this);
            }
        }

        /// <summary>
        /// Check if the holder has a specific class
        /// </summary>
        public bool HasClass(D_ClassEffect classData)
        {
            return ClassesList.Contains(classData);
        }

        /// <summary>
        /// Check if class is active by looking for its effect components
        /// </summary>
        public bool IsClassActive(D_ClassEffect classData)
        {
            foreach (var effectData in classData.effectDependencyList)
            {
                var componentType = effectData.Dependency;
                if (TryGetComponent(componentType, out var component))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Adds ClassEffectComponents to the GameObject based on the effects defined in the class data.
        /// </summary>
        private void AddClassEffectComponents(D_ClassEffect classData)
        {
            foreach (var effectData in classData.effectDependencyList)
            {
                var componentType = effectData.Dependency;

                if (!TryGetComponent(componentType, out var existingComponent))
                {
                    var newComponent = gameObject.AddComponent(componentType) as ClassEffect;
                    if (newComponent != null)
                    {
                        newComponent.Initialize(classData);
                    }
                }
            }
        }

        /// <summary>
        /// Removes ClassEffectComponents from the GameObject based on the effects defined in the class data.
        /// </summary>
        private void RemoveClassEffectComponents(D_ClassEffect classData)
        {
            foreach (var effectData in classData.effectDependencyList)
            {
                var componentType = effectData.Dependency;

                if (TryGetComponent(componentType, out var component))
                {
                    Destroy(component);
                }
            }
        }

        protected override void OnDisable()
        {
            base.OnDisable();

            // Stop any running coroutines when object is disabled (e.g., returned to pool)
            StopAllCoroutines();

            // Clear from any placement slot when disabled (prevents disabled objects from being moved)
            if (placeable != null && PlacementController.Instance != null)
            {
                var occupiedSlot = PlacementController.Instance.GetSlotOccupiedBy(placeable);
                if (occupiedSlot != null)
                {
                    occupiedSlot.ClearSlot();
                }
            }

            // Unregister from class tracker when disabled
            if (ClassTracker.Instance != null && isRegisteredWithTracker)
            {
                ClassTracker.Instance.UnregisterClassHolder(this);
                isRegisteredWithTracker = false;
            }
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            if (ClassTracker.Instance != null && isRegisteredWithTracker)
            {
                ClassTracker.Instance.UnregisterClassHolder(this);
                isRegisteredWithTracker = false;
            }
        }
    }
}
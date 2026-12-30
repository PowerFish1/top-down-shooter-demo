using Powerfish.CoreSystem.CoreComponents;
using Powerfish.EntitySystem._Player;
using Powerfish.GameManagement.CharacterSelection;
using Powerfish.LevelManagement;
using Powerfish.MapManagement;
using UnityEngine;

namespace Powerfish.GameManagement.Placement
{
    /// <summary>
    /// Controls entity placement on subcells within the safe zone map cell
    /// Works with any entity that has a Placeable CoreComponent
    /// </summary>
    public class PlacementController : MonoBehaviour
    {
        public static PlacementController Instance { get; private set; }
        public Placeable CurrentDraggingPlaceable { get; set; }

        [Header("Placement Settings")]
        [SerializeField] private PlacementSlot placementSlotPrefab;

        private System.Collections.Generic.List<PlacementSlot> allBoardPlacementSlots = new System.Collections.Generic.List<PlacementSlot>();
        [SerializeField] private System.Collections.Generic.List<PlacementSlot> allBenchPlacementSlots;

        // Board character tracking
        private System.Collections.Generic.List<Placeable> boardCharacters = new System.Collections.Generic.List<Placeable>();
        public int MaxBoardCharacters => _Player.Instance.Level;

        public int TotalAmountOfAvailablePlacementSlots => (MaxBoardCharacters + allBenchPlacementSlots.Count) - allCharacters.Count;

        // Public accessor for bench slots
        public System.Collections.Generic.List<PlacementSlot> AllBenchSlots => allBenchPlacementSlots;

        // Parent objects for character hierarchy management
        public GameObject characterParent;
        public GameObject BoardCharactersParent { get; private set; }

        // Character type lists for efficient access
        private System.Collections.Generic.List<EntitySystem.Character.Character> allCharacters = new System.Collections.Generic.List<EntitySystem.Character.Character>();
        [SerializeField] private System.Collections.Generic.List<EntitySystem.Character.Character> boardCharactersList = new System.Collections.Generic.List<EntitySystem.Character.Character>();

        public System.Collections.Generic.List<EntitySystem.Character.Character> AllCharacters => allCharacters;
        public System.Collections.Generic.List<EntitySystem.Character.Character> BoardCharactersList => boardCharactersList;

        // Events
        public System.Action<Placeable> OnEntitySelected;
        public System.Action<Placeable> OnEntityDeselected;
        public System.Action<Placeable, Vector2Int> OnEntityPlaced;
        public System.Action<Placeable, Placeable> OnEntitiesSwapped;
        public System.Action OnBoardCharactersChanged;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }

        private void Start()
        {
            InitializeParentObjects();
            SpawnObjectsAtSafeZoneSubCells();
            LevelManager.Instance.OnLevelStatusChanged += HandleLevelStatusChanged;
        }

        /// <summary>
        /// Initialize the parent objects for character hierarchy management
        /// </summary>
        private void InitializeParentObjects()
        {
            // Find existing CharacterParent or create it
            characterParent = GameObject.Find("CharacterParent");
            if (characterParent == null)
            {
                characterParent = new GameObject("CharacterParent");
            }

            // Create BoardCharacters parent as child of CharacterParent
            BoardCharactersParent = new GameObject("BoardCharacters");
            BoardCharactersParent.transform.SetParent(characterParent.transform);
        }

        /// <summary>
        /// Spawns empty placement slot objects at each subcell position within the safe zone
        /// </summary>
        private void SpawnObjectsAtSafeZoneSubCells()
        {
            var mapSettings = BoundaryManager.Instance.MapBoundarySettingsData;
            var subcellWorldPositions = mapSettings.GetSafeZoneSubCellWorldPositions();

            GameObject parent = new GameObject("BoardCells");

            for (int i = 0; i < subcellWorldPositions.Count; i++)
            {
                Vector2 worldPos = subcellWorldPositions[i];

                var placementSlotObj = Instantiate(placementSlotPrefab);
                placementSlotObj.transform.position = new Vector3(worldPos.x, worldPos.y, -0.1f);
                placementSlotObj.transform.SetParent(parent.transform);
                placementSlotObj.SetSlotType(SlotType.Board);

                // Subscribe to board character events
                placementSlotObj.OnBoardCharacterAdded += HandleBoardCharacterAdded;
                placementSlotObj.OnBoardCharacterRemoved += HandleBoardCharacterRemoved;

                allBoardPlacementSlots.Add(placementSlotObj);
            }

            // Note: We don't subscribe to bench slot events for board character tracking
            // since bench slots don't affect board character count

            var selectedCharacterInitializer = FindFirstObjectByType<SelectedCharacterInitializer>();
            selectedCharacterInitializer.Initialize();
        }

        private void HandleBoardCharacterAdded(Placeable placeable, PlacementSlot slot)
        {
            if (slot.SlotType == SlotType.Board && !boardCharacters.Contains(placeable))
            {
                boardCharacters.Add(placeable);
                // Move character to BoardCharacters parent
                MoveCharacterToBoardParent(placeable);

                // Add to Character type list
                var character = placeable.Core.Root.GetComponent<EntitySystem.Character.Character>();
                if (character != null)
                {
                    if (!allCharacters.Contains(character))
                    {
                        allCharacters.Add(character);
                    }
                    if (!boardCharactersList.Contains(character))
                    {
                        boardCharactersList.Add(character);
                        OnBoardCharactersChanged?.Invoke();
                    }
                }

                // Debug.Log($"Board character added: {placeable.name}. Total board characters: {boardCharacters.Count}/{MaxBoardCharacters}");
            }
        }

        private void HandleBoardCharacterRemoved(Placeable placeable, PlacementSlot slot)
        {
            if (slot.SlotType == SlotType.Board && boardCharacters.Contains(placeable))
            {
                boardCharacters.Remove(placeable);

                // Don't try to reparent if character is inactive (being returned to pool) or dead
                var character = placeable.Core.Root.GetComponent<EntitySystem.Character.Character>();
                bool isActive = placeable.Core.Root.gameObject.activeInHierarchy;
                bool isDead = character != null && character.Death != null && character.Death.IsDead;

                // Only remove from boardCharactersList if the character is being moved (not dead/inactive)
                // Dead characters should stay in the list so they can be revived between waves
                if (character != null && isActive && !isDead && boardCharactersList.Contains(character))
                {
                    boardCharactersList.Remove(character);
                    OnBoardCharactersChanged?.Invoke();
                }

                if (isActive && !isDead)
                {
                    // Move character back to CharacterParent (bench) only if they're alive and active
                    MoveCharacterToCharacterParent(placeable);
                }

                // Debug.Log($"Board character removed: {placeable.name}. Total board characters: {boardCharacters.Count}/{MaxBoardCharacters}");
            }
        }

        private void HandleLevelStatusChanged(LevelStates status)
        {
            if (status == LevelStates.Started)
            {
                MoveBenchCharactersToBoardForWave();
            }
        }

        /// <summary>
        /// Moves characters from bench to available board slots when wave starts
        /// </summary>
        private void MoveBenchCharactersToBoardForWave()
        {
            if (allBenchPlacementSlots == null) return;

            // Get available board slots
            var availableBoardSlots = new System.Collections.Generic.List<PlacementSlot>();
            foreach (var boardSlot in allBoardPlacementSlots)
            {
                if (boardSlot.CurrentState == PlacementState.Empty)
                {
                    availableBoardSlots.Add(boardSlot);
                }
            }

            // Get characters from bench
            var benchCharacters = new System.Collections.Generic.List<System.Tuple<Placeable, PlacementSlot>>();
            foreach (var benchSlot in allBenchPlacementSlots)
            {
                if (benchSlot.CurrentPlaceable != null)
                {
                    benchCharacters.Add(new System.Tuple<Placeable, PlacementSlot>(benchSlot.CurrentPlaceable, benchSlot));
                }
            }

            // Move characters from bench to board (up to player level limit and available slots)
            int maxToMove = Mathf.Min(
                MaxBoardCharacters - boardCharacters.Count,  // Room on board based on level
                availableBoardSlots.Count,                   // Available board slots
                benchCharacters.Count                        // Available bench characters
            );

            for (int i = 0; i < maxToMove; i++)
            {
                // Double-check board limit before each placement (safety check)
                if (!CanAddCharacterToBoard())
                {
                    Debug.LogWarning($"Board character limit reached ({boardCharacters.Count}/{MaxBoardCharacters}). Stopping auto-placement.");
                    break;
                }

                var benchChar = benchCharacters[i];
                var targetBoardSlot = availableBoardSlots[i];

                // Clear from bench slot
                benchChar.Item2.ClearSlot();

                // Place on board slot
                bool placed = targetBoardSlot.TryPlaceObject(benchChar.Item1);

                if (placed)
                {
                    // Lock the character (make it non-placeable)
                    benchChar.Item1.SetPlaceable(false);
                }
                else
                {
                    // If placement failed, put back on bench
                    benchChar.Item2.TryPlaceObject(benchChar.Item1);
                }
            }

            // Debug.Log($"Moved {maxToMove} characters from bench to board. Board: {boardCharacters.Count}/{MaxBoardCharacters}");
        }

        /// <summary>
        /// Checks if a new character can be added to the board without exceeding the level limit
        /// </summary>
        public bool CanAddCharacterToBoard()
        {
            return boardCharacters.Count < MaxBoardCharacters;
        }

        /// <summary>
        /// Get all placement slots (both board and bench)
        /// </summary>
        private System.Collections.Generic.IEnumerable<PlacementSlot> GetAllSlots()
        {
            foreach (var slot in allBoardPlacementSlots)
                yield return slot;

            if (allBenchPlacementSlots != null)
            {
                foreach (var slot in allBenchPlacementSlots)
                    yield return slot;
            }
        }

        /// <summary>
        /// Find the closest available placement slot to a given position
        /// </summary>
        public PlacementSlot FindClosestAvailableSlot(Vector2 position)
        {
            PlacementSlot closestSlot = null;
            float closestDistance = float.MaxValue;
            float cellSize = BoundaryManager.Instance.MapBoundarySettingsData.CellSize;

            foreach (var slot in GetAllSlots())
            {
                if (slot.CurrentState == PlacementState.Empty)
                {
                    float distance = Vector2.Distance(position, slot.Position);
                    if (distance <= cellSize && distance < closestDistance)
                    {
                        closestDistance = distance;
                        closestSlot = slot;
                    }
                }
            }

            return closestSlot;
        }

        /// <summary>
        /// Find the closest slot (empty or filled) to a given position
        /// </summary>
        public PlacementSlot FindClosestSlot(Vector2 position)
        {
            PlacementSlot closestSlot = null;
            float closestDistance = float.MaxValue;
            float cellSize = BoundaryManager.Instance.MapBoundarySettingsData.CellSize;

            foreach (var slot in GetAllSlots())
            {
                float distance = Vector2.Distance(position, slot.Position);
                if (distance <= cellSize && distance < closestDistance)
                {
                    closestDistance = distance;
                    closestSlot = slot;
                }
            }

            return closestSlot;
        }

        /// <summary>
        /// Try to place a placeable object at the closest slot (supports swapping)
        /// </summary>
        public bool TryPlaceAtClosestSlot(Placeable placeable, Vector2 position)
        {
            // First, get the original slot this placeable might occupy
            PlacementSlot originalSlot = GetSlotOccupiedBy(placeable);

            var closestSlot = FindClosestSlot(position);
            if (closestSlot != null)
            {
                // Clear from original slot only if we found a valid target
                if (originalSlot != null)
                {
                    originalSlot.ClearSlot();
                }

                if (closestSlot.CurrentState == PlacementState.Empty)
                {
                    // Simple placement
                    bool success = closestSlot.TryPlaceObject(placeable);
                    if (success)
                    {
                        OnEntityPlaced?.Invoke(placeable, Vector2Int.zero);
                        return true;
                    }
                }
                else
                {
                    // Swapping
                    Placeable otherPlaceable = closestSlot.SwapObject(placeable);

                    if (otherPlaceable != null)
                    {
                        // Place the swapped object in the original slot if it exists
                        if (originalSlot != null)
                        {
                            originalSlot.TryPlaceObject(otherPlaceable);
                        }
                        else
                        {
                            // If no original slot, move to the dragging position
                            otherPlaceable.Core.Root.transform.position = position;
                        }

                        OnEntitiesSwapped?.Invoke(placeable, otherPlaceable);
                        return true;
                    }
                    else
                    {
                        // Swap was not allowed
                        return false;
                    }
                }
            }

            // Placement failed - restore original slot if it existed
            if (originalSlot != null)
            {
                originalSlot.TryPlaceObject(placeable);
            }

            return false;
        }

        /// <summary>
        /// Get the slot that a placeable currently occupies
        /// </summary>
        public PlacementSlot GetSlotOccupiedBy(Placeable placeable)
        {
            foreach (var slot in GetAllSlots())
            {
                if (slot.IsOccupiedBy(placeable))
                {
                    return slot;
                }
            }
            return null;
        }

        /// <summary>
        /// Clear a placeable from any slot it might be occupying
        /// </summary>
        public void ClearPlaceableFromSlots(Placeable placeable)
        {
            foreach (var slot in GetAllSlots())
            {
                if (slot.IsOccupiedBy(placeable))
                {
                    slot.ClearSlot();
                    break;
                }
            }
        }

        /// <summary>
        /// Find the first available bench slot from right to left
        /// </summary>
        public PlacementSlot FindFirstAvailableBenchSlot()
        {
            if (allBenchPlacementSlots == null || allBenchPlacementSlots.Count == 0)
                return null;

            // Sort bench slots by X position (right to left = descending order)
            var sortedBenchSlots = new System.Collections.Generic.List<PlacementSlot>(allBenchPlacementSlots);
            sortedBenchSlots.Sort((a, b) => b.Position.x.CompareTo(a.Position.x));

            // Find first empty slot from right to left
            foreach (var slot in sortedBenchSlots)
            {
                if (slot.CurrentState == PlacementState.Empty)
                {
                    return slot;
                }
            }

            return null;
        }

        public PlacementSlot FindFirstAvaiablePlacementSlot()
        {
            // Try bench slots first
            var benchSlot = FindFirstAvailableBenchSlot();
            if (benchSlot != null)
                return benchSlot;
            // If no bench slots, try board slots
            return FindRandomAvailableBoardSlot();
        }

        /// <summary>
        /// Find a random available board slot (respects MaxBoardCharacters level limit)
        /// </summary>
        public PlacementSlot FindRandomAvailableBoardSlot()
        {
            if (allBoardPlacementSlots == null || allBoardPlacementSlots.Count == 0)
                return null;

            // Check if we can add more characters to the board (respects player level limit)
            if (!CanAddCharacterToBoard())
                return null;

            // Get all empty board slots
            var availableBoardSlots = new System.Collections.Generic.List<PlacementSlot>();
            foreach (var slot in allBoardPlacementSlots)
            {
                if (slot.CurrentState == PlacementState.Empty)
                {
                    availableBoardSlots.Add(slot);
                }
            }

            if (availableBoardSlots.Count == 0)
                return null;

            // Return random available slot
            int randomIndex = UnityEngine.Random.Range(0, availableBoardSlots.Count);
            return availableBoardSlots[randomIndex];
        }

        /// <summary>
        /// Try to place a character using bench-first logic (right to left), then random board slot
        /// </summary>
        public bool TryPlaceCharacterAtOptimalSlot(Placeable placeable)
        {
            // First try bench slots (right to left)
            PlacementSlot targetSlot = FindFirstAvailableBenchSlot();

            // If no bench slots available, try random board slot
            if (targetSlot == null)
            {
                targetSlot = FindRandomAvailableBoardSlot();
            }

            // If we found a slot, place the character
            if (targetSlot != null)
            {
                bool success = targetSlot.TryPlaceObject(placeable);
                if (success)
                {
                    OnEntityPlaced?.Invoke(placeable, Vector2Int.zero);
                    return true;
                }
            }

            Debug.LogWarning("No available slots found for character placement");
            return false;
        }

        /// <summary>
        /// Move a character to the BoardCharacters parent (when placed on board)
        /// </summary>
        private void MoveCharacterToBoardParent(Placeable placeable)
        {
            // Don't try to reparent during shutdown or if parent is being destroyed
            if (this == null || BoardCharactersParent == null || !BoardCharactersParent.activeInHierarchy)
                return;

            if (placeable != null && BoardCharactersParent != null)
            {
                var characterRoot = placeable.Core.Root;
                if (characterRoot != null && characterRoot.transform.parent != BoardCharactersParent.transform)
                {
                    characterRoot.transform.SetParent(BoardCharactersParent.transform);
                }
            }
        }

        /// <summary>
        /// Move a character to the CharacterParent (when placed on bench or removed from board)
        /// </summary>
        private void MoveCharacterToCharacterParent(Placeable placeable)
        {
            // Don't try to reparent during shutdown or if parent is being destroyed
            if (this == null || characterParent == null || !characterParent.activeInHierarchy)
                return;

            if (placeable != null && characterParent != null)
            {
                var characterRoot = placeable.Core.Root;
                if (characterRoot != null && characterRoot.transform.parent != characterParent.transform)
                {
                    characterRoot.transform.SetParent(characterParent.transform);
                }
            }
        }

        /// <summary>
        /// Get the appropriate parent for a character based on slot type
        /// </summary>
        public Transform GetCharacterParentForSlotType(SlotType slotType)
        {
            return slotType == SlotType.Board ? BoardCharactersParent.transform : characterParent.transform;
        }

        /// <summary>
        /// Ensure character is in correct parent based on current slot type
        /// </summary>
        public void EnsureCharacterInCorrectParent(Placeable placeable)
        {
            PlacementSlot currentSlot = GetSlotOccupiedBy(placeable);
            if (currentSlot != null)
            {
                if (currentSlot.SlotType == SlotType.Board)
                {
                    MoveCharacterToBoardParent(placeable);
                }
                else
                {
                    MoveCharacterToCharacterParent(placeable);
                }
            }
        }

        /// <summary>
        /// Register a character to the all characters list (called when character is created)
        /// </summary>
        public void RegisterCharacter(EntitySystem.Character.Character character)
        {
            if (character != null && !allCharacters.Contains(character))
            {
                allCharacters.Add(character);
            }
        }

        /// <summary>
        /// Unregister a character from all lists (called when character is destroyed/returned to pool)
        /// </summary>
        public void UnregisterCharacter(EntitySystem.Character.Character character)
        {
            if (character != null)
            {
                allCharacters.Remove(character);
                boardCharactersList.Remove(character);
            }
        }

        private void OnDestroy()
        {
            // Unsubscribe from level events
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.OnLevelStatusChanged -= HandleLevelStatusChanged;
            }

            // Unsubscribe from board slot events
            foreach (var boardSlot in allBoardPlacementSlots)
            {
                if (boardSlot != null)
                {
                    boardSlot.OnBoardCharacterAdded -= HandleBoardCharacterAdded;
                    boardSlot.OnBoardCharacterRemoved -= HandleBoardCharacterRemoved;
                }
            }

            // Note: We don't need to unsubscribe from bench slot events since we never subscribed to them
        }
    }
}
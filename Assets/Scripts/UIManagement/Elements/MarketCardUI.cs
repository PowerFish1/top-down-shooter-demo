using Powerfish.CoreSystem.CoreComponents;
using Powerfish.EntitySystem._Player;
using Powerfish.EntitySystem.Character.Data;
using Powerfish.GameManagement.Placement;
using Powerfish.ObjectPoolSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Powerfish.UIManagement.Elements
{
    public class MarketCardUI : MonoBehaviour
    {
        [Header("Character Data")]
        [SerializeField] private D_Character characterData;

        [field: Header("Object References")]
        [field: SerializeField] public Button BuyCardButton { get; private set; }
        [field: SerializeField] public Image DisabledDemonstratorImage { get; private set; }
        [SerializeField] private Image cardRarityBackgroundImage;
        [SerializeField] private Image characterIconImage;
        [SerializeField] private Image[] classIconImages = new Image[4]; // Maximum of 4 classes
        [SerializeField] private TextMeshProUGUI[] classNameTexts = new TextMeshProUGUI[4]; // Maximum of 4 classes
        [SerializeField] private TextMeshProUGUI characterNameText;
        [SerializeField] private TextMeshProUGUI characterPriceText;

        [Header("Class Display Settings")]
        [SerializeField] private GameObject[] classContainers = new GameObject[4]; // Parent objects for each class display

        [Header("Editor Tools")]
        [SerializeField] private bool autoUpdateInEditor = false;

        public event System.Action<D_Character> OnCharacterBought;

        private void Start()
        {
            // Wire up the buy button
            if (BuyCardButton != null)
            {
                BuyCardButton.onClick.AddListener(TryBuyCharacter);
            }
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            // Auto-update when data changes in editor
            if (autoUpdateInEditor && characterData != null)
            {
                // Delay the update to avoid issues during object creation
                UnityEditor.EditorApplication.delayCall += () => BuildCard(false);
            }
            else if (autoUpdateInEditor && characterData == null)
            {
                // Clear card when data is null without warnings
                UnityEditor.EditorApplication.delayCall += () => ClearCard(false);
            }
        }
#endif

        /// <summary>
        /// Build the card UI based on the character data
        /// </summary>
        [ContextMenu("Build Card")]
        public void BuildCard()
        {
            BuildCard(true);
        }

        /// <summary>
        /// Build the card UI based on the character data with optional logging
        /// </summary>
        public void BuildCard(bool showWarnings = true)
        {
            if (characterData == null)
            {
                if (showWarnings)
                    Debug.LogWarning("Card data is null! Cannot build card.");
                ClearCard(false);
                return;
            }

            SetupBasicInfo();
            SetupCharacterIcon();
            SetupClasses();

        }

        /// <summary>
        /// Setup basic character information
        /// </summary>
        private void SetupBasicInfo()
        {
            // Set character name
            if (characterNameText != null)
            {
                characterNameText.text = characterData.CharacterName;
            }
            else
            {
                Debug.LogWarning("CharacterNameText is not assigned!");
            }

            // Set character price
            if (characterPriceText != null)
            {
                characterPriceText.text = characterData.CharactePrice.ToString();
            }
            else
            {
                Debug.LogWarning("CharacterPriceText is not assigned!");
            }

            // Set rarity background color
            if (cardRarityBackgroundImage != null)
            {
                cardRarityBackgroundImage.color = characterData.GetRarityColor();
            }
            else
            {
                Debug.LogWarning("CardRarityBackgroundImage is not assigned!");
            }
        }

        /// <summary>
        /// Setup character icon
        /// </summary>
        private void SetupCharacterIcon()
        {
            if (characterIconImage != null)
            {
                if (characterData.CharacterIcon != null)
                {
                    characterIconImage.sprite = characterData.CharacterIcon;
                    characterIconImage.color = Color.white; // Ensure it's visible
                }
                else
                {
                    Debug.LogWarning($"Character icon is missing for: {characterData.CharacterName}");
                    characterIconImage.sprite = null;
                }
            }
            else
            {
                Debug.LogWarning("CharacterIconImage is not assigned!");
            }
        }

        /// <summary>
        /// Setup class icons and names, hiding unused slots
        /// </summary>
        private void SetupClasses()
        {
            int classCount = characterData.CharacterClasses != null ? characterData.CharacterClasses.Count : 0;


            // Loop through all class slots (0-3)
            for (int i = 0; i < 4; i++)
            {
                bool shouldShow = i < classCount;

                // Handle class containers (if using parent objects)
                if (classContainers.Length > i && classContainers[i] != null)
                {
                    classContainers[i].SetActive(shouldShow);

                    if (shouldShow)
                    {
                        Debug.Log($"Showing class container {i} for class: {characterData.CharacterClasses[i].className}");
                    }
                    else
                    {
                        Debug.Log($"Hiding class container {i}");
                    }
                }

                // Handle individual class icon images
                if (classIconImages.Length > i && classIconImages[i] != null)
                {
                    classIconImages[i].gameObject.SetActive(shouldShow);

                    if (shouldShow && characterData.CharacterClasses[i].classIcon != null)
                    {
                        classIconImages[i].sprite = characterData.CharacterClasses[i].classIcon;
                        classIconImages[i].color = Color.white; // Ensure it's visible
                    }
                    else if (shouldShow)
                    {
                        Debug.LogWarning($"Class icon missing for class: {characterData.CharacterClasses[i].className}");
                    }
                }

                // Handle individual class name texts
                if (classNameTexts.Length > i && classNameTexts[i] != null)
                {
                    classNameTexts[i].gameObject.SetActive(shouldShow);

                    if (shouldShow)
                    {
                        classNameTexts[i].text = characterData.CharacterClasses[i].className;
                    }
                }
            }
        }

        /// <summary>
        /// Clear all card data (useful when no data is assigned)
        /// </summary>
        [ContextMenu("Clear Card")]
        public void ClearCard()
        {
            ClearCard(true);
        }

        /// <summary>
        /// Clear all card data with optional logging
        /// </summary>
        public void ClearCard(bool showLog = true)
        {
            // Clear text fields
            if (characterNameText != null)
                characterNameText.text = "";

            if (characterPriceText != null)
                characterPriceText.text = "";

            // Clear character icon
            if (characterIconImage != null)
                characterIconImage.sprite = null;

            // Hide all class elements
            for (int i = 0; i < 4; i++)
            {
                if (classContainers.Length > i && classContainers[i] != null)
                    classContainers[i].SetActive(false);

                if (classIconImages.Length > i && classIconImages[i] != null)
                {
                    classIconImages[i].gameObject.SetActive(false);
                    classIconImages[i].sprite = null;
                }

                if (classNameTexts.Length > i && classNameTexts[i] != null)
                {
                    classNameTexts[i].gameObject.SetActive(false);
                    classNameTexts[i].text = "";
                }
            }

            if (showLog)
                Debug.Log("Card cleared");
        }

        /// <summary>
        /// Validate that all required references are assigned
        /// </summary>
        [ContextMenu("Validate References")]
        public void ValidateReferences()
        {
            bool isValid = true;

            if (characterNameText == null)
            {
                Debug.LogError("CharacterNameText is not assigned!");
                isValid = false;
            }

            if (characterPriceText == null)
            {
                Debug.LogError("CharacterPriceText is not assigned!");
                isValid = false;
            }

            if (characterIconImage == null)
            {
                Debug.LogError("CharacterIconImage is not assigned!");
                isValid = false;
            }

            // Check class arrays
            for (int i = 0; i < 4; i++)
            {
                if (classIconImages.Length <= i || classIconImages[i] == null)
                {
                    Debug.LogWarning($"ClassIconImages[{i}] is not assigned!");
                }

                if (classNameTexts.Length <= i || classNameTexts[i] == null)
                {
                    Debug.LogWarning($"ClassNameTexts[{i}] is not assigned!");
                }

                if (classContainers.Length <= i || classContainers[i] == null)
                {
                    Debug.LogWarning($"ClassContainers[{i}] is not assigned!");
                }
            }

            if (isValid)
            {
                Debug.Log("All required references are properly assigned!");
            }
        }

        public void SetCharacterData(D_Character characterData)
        {
            this.characterData = characterData;
            BuildCard();
        }

        /// <summary>
        /// Attempts to buy the character if player has enough gold
        /// </summary>
        public void TryBuyCharacter()
        {
            if (characterData == null)
            {
                Debug.LogError("Cannot buy character: No character data assigned!");
                return;
            }

            if (_Player.Instance == null)
            {
                Debug.LogError("Cannot buy character: Player instance not found!");
                return;
            }

            int characterPrice = characterData.CharactePrice;

            // STEP 1: Check if player has enough gold
            if (_Player.Instance.TotalGold < characterPrice)
            {
                Debug.LogWarning($"Not enough gold to buy {characterData.CharacterName}! Required: {characterPrice}, Have: {_Player.Instance.TotalGold}");
                return;
            }

            // STEP 2: ALWAYS check merge opportunity first (priority over normal placement)
            bool canMerge = MergeSystem.MergeController.Instance.IsOneAwayFromMergeOnBoard(characterData);

            if (canMerge)
            {
                // Execute merge: purchased character acts as virtual third character
                _Player.Instance.TotalGold -= characterPrice;
                OnCharacterBought?.Invoke(characterData);
                DisabledDemonstratorImage.gameObject.SetActive(true);
                BuyCardButton.interactable = false;

                MergeSystem.MergeController.Instance.MergeOneStarPair(characterData);

                Debug.Log($"Bought {characterData.CharacterName} and triggered merge! 2 characters merged into 1 higher star level.");
                return;
            }

            // STEP 3: No merge opportunity - check if there are available slots for normal placement
            // During wave states (Started/Resume), ONLY bench slots are available
            LevelManagement.LevelStates currentLevelState = LevelManagement.LevelManager.Instance.CurrentLevelStatus;
            bool isWaveActive = currentLevelState == LevelManagement.LevelStates.Started ||
                                currentLevelState == LevelManagement.LevelStates.Resume;

            int availableSlots;
            if (isWaveActive)
            {
                // During waves, only count bench slots
                int availableBenchSlots = 0;
                foreach (var benchSlot in PlacementController.Instance.AllBenchSlots)
                {
                    if (benchSlot.CurrentState == PlacementState.Empty)
                    {
                        availableBenchSlots++;
                    }
                }
                availableSlots = availableBenchSlots;
            }
            else
            {
                // During preparation, count all slots
                availableSlots = PlacementController.Instance.TotalAmountOfAvailablePlacementSlots;
            }

            if (availableSlots == 0)
            {
                // Cannot merge and no slots available - show popup and abort
                if (UIManager.Instance != null)
                {
                    string message = isWaveActive ? "Bench is full!" : "No available slots!";
                    UIManager.Instance.ShowPopup(message, transform.position, PopupType.Warning);
                }
                Debug.LogWarning($"Cannot buy {characterData.CharacterName}: No available slots and no merge opportunity!");
                return;
            }

            // STEP 4: Slots available - proceed with normal purchase
            // Validate character prefab exists
            if (characterData.CharacterPrefab == null)
            {
                Debug.LogError($"Cannot buy {characterData.CharacterName}: Character prefab is missing!");
                return;
            }

            // Find available slot (bench first, then board ONLY if not in wave)
            PlacementSlot targetSlot = FindAvailableBenchSlot();
            if (targetSlot == null && !isWaveActive)
            {
                // Only try board slots during preparation phase
                targetSlot = PlacementController.Instance.FindRandomAvailableBoardSlot();
            }

            // Final safety check - if no slot found despite availableSlots > 0
            if (targetSlot == null)
            {
                if (UIManager.Instance != null)
                {
                    UIManager.Instance.ShowPopup("No available slots!", transform.position, PopupType.Warning);
                }
                Debug.LogWarning("Cannot buy character: Failed to find slot despite count showing available!");
                return;
            }

            // All checks passed - NOW deduct gold
            _Player.Instance.TotalGold -= characterPrice;
            OnCharacterBought?.Invoke(characterData);
            DisabledDemonstratorImage.gameObject.SetActive(true);
            BuyCardButton.interactable = false;

            // Instantiate character using PoolManager
            var characterInstance = PoolManager.Instance.MainPools.GetObject(characterData.CharacterPrefab);

            if (characterInstance != null)
            {
                // Get character parent from PlacementController (manages the hierarchy)
                if (PlacementController.Instance != null && PlacementController.Instance.characterParent != null)
                {
                    characterInstance.transform.SetParent(PlacementController.Instance.characterParent.transform);
                }
                else
                {
                    Debug.LogWarning("CharacterParent not found in PlacementController! Character will be placed without parent.");
                }

                characterInstance.Initialize();

                // Reset MergeRegistrar star level back to 1
                MergeRegistrar mergeRegistrar = characterInstance.Core.GetCoreComponent<MergeRegistrar>();
                if (mergeRegistrar != null)
                {
                    mergeRegistrar.SetStarLevel(1);
                }

                // Get the Placeable component
                Placeable placeableComponent = characterInstance.GetComponentInChildren<Placeable>();

                if (placeableComponent != null)
                {
                    // Place character in the target slot (board or bench)
                    bool placed = targetSlot.TryPlaceObject(placeableComponent);

                    if (placed)
                    {
                        // Debug.Log($"Successfully bought and placed {characterData.CharacterName} for {characterPrice} gold!");
                    }
                    else
                    {
                        // This should rarely happen since we check for available slot before instantiating
                        Debug.LogWarning($"Unexpected: Failed to place {characterData.CharacterName} in confirmed slot! Slot may have become invalid.");

                        // Show warning popup
                        if (UIManager.Instance != null)
                        {
                            UIManager.Instance.ShowPopup("Placement failed! Gold refunded.", transform.position, PopupType.Warning);
                        }

                        // Return the character to pool if placement failed
                        PoolManager.Instance.MainPools.ReturnObject(characterData.CharacterPrefab);

                        // Refund gold and re-enable button
                        _Player.Instance.TotalGold += characterPrice;
                        DisabledDemonstratorImage.gameObject.SetActive(false);
                        BuyCardButton.interactable = true;
                    }
                }
                else
                {
                    Debug.LogWarning($"Character prefab {characterData.CharacterName} doesn't have a Placeable component!");

                    // Show warning popup
                    if (UIManager.Instance != null)
                    {
                        UIManager.Instance.ShowPopup("Character setup error!", transform.position, PopupType.Warning);
                    }

                    // Return the character to pool if no placeable component
                    PoolManager.Instance.MainPools.ReturnObject(characterData.CharacterPrefab);

                    // Refund gold and re-enable button
                    _Player.Instance.TotalGold += characterPrice;
                    DisabledDemonstratorImage.gameObject.SetActive(false);
                    BuyCardButton.interactable = true;
                }
            }
            else
            {
                Debug.LogWarning($"Failed to instantiate character {characterData.CharacterName} from PoolManager!");

                // Show warning popup
                if (UIManager.Instance != null)
                {
                    UIManager.Instance.ShowPopup("Failed to create character!", transform.position, PopupType.Warning);
                }

                // Refund the gold if instantiation failed and re-enable button
                _Player.Instance.TotalGold += characterPrice;
                DisabledDemonstratorImage.gameObject.SetActive(false);
                BuyCardButton.interactable = true;
            }
        }

        /// <summary>
        /// Finds the first available bench slot
        /// </summary>
        private PlacementSlot FindAvailableBenchSlot()
        {
            if (PlacementController.Instance == null)
            {
                Debug.LogError("PlacementController instance not found!");
                return null;
            }

            return PlacementController.Instance.FindFirstAvailableBenchSlot();
        }

        /// <summary>
        /// Get debug information about the current card state
        /// </summary>
        [ContextMenu("Debug Card Info")]
        public void DebugCardInfo()
        {
            if (characterData == null)
            {
                Debug.Log("No card data assigned");
                return;
            }

            Debug.Log($"=== Card Debug Info ===");
            Debug.Log($"Character Name: {characterData.CharacterName}");
            Debug.Log($"Character Price: {characterData.CharactePrice}");
            Debug.Log($"Character Description: {characterData.CharacterDescription}");
            Debug.Log($"Has Icon: {characterData.CharacterIcon != null}");

            if (characterData.CharacterClasses != null)
            {
                Debug.Log($"Number of Classes: {characterData.CharacterClasses.Count}");
                for (int i = 0; i < characterData.CharacterClasses.Count; i++)
                {
                    var classData = characterData.CharacterClasses[i];
                    Debug.Log($"  Class {i}: {classData.className} (Has Icon: {classData.classIcon != null})");
                }
            }
            else
            {
                Debug.Log("No classes assigned");
            }
        }

        /// <summary>
        /// Auto-assign references by finding them in children (helper method)
        /// </summary>
        [ContextMenu("Auto-Assign References")]
        public void AutoAssignReferences()
        {
            // This is a helper method to try to automatically find and assign references
            // You can customize this based on your naming conventions

            if (characterNameText == null)
                characterNameText = transform.Find("CharacterName")?.GetComponent<TextMeshProUGUI>();

            if (characterPriceText == null)
                characterPriceText = transform.Find("CharacterPrice")?.GetComponent<TextMeshProUGUI>();

            if (characterIconImage == null)
                characterIconImage = transform.Find("CharacterIcon")?.GetComponent<Image>();

            // Try to find class elements
            for (int i = 0; i < 4; i++)
            {
                if (classContainers[i] == null)
                    classContainers[i] = transform.Find($"Class{i}")?.gameObject;

                if (classIconImages[i] == null)
                    classIconImages[i] = transform.Find($"Class{i}/ClassIcon")?.GetComponent<Image>();

                if (classNameTexts[i] == null)
                    classNameTexts[i] = transform.Find($"Class{i}/ClassName")?.GetComponent<TextMeshProUGUI>();
            }

            Debug.Log("Auto-assignment complete. Check references and run Validate References.");
        }

        private void OnDestroy()
        {
            // Clean up button listener to prevent memory leaks
            if (BuyCardButton != null)
            {
                BuyCardButton.onClick.RemoveListener(TryBuyCharacter);
            }
        }
    }
}
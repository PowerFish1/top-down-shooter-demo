using Powerfish.CoreSystem.CoreComponents;
using Powerfish.CoreSystem.StatSystem;
using Powerfish.EntitySystem.Character;
using Powerfish.EntitySystem.Character.Data;
using Powerfish.GameManagement.CharacterSelection;
using Powerfish.ItemSystem.Data;
using Powerfish.WeaponSystem.Data;
using Powerfish.UnlockingSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Powerfish.UIManagement.Elements
{
    public class CharacterDetailsUI : MonoBehaviour
    {
        [Header("Character Data")]
        public D_Character CharacterData;
        public Character Character { get; private set; }

        [Header("Object References")]
        [SerializeField] private Image CharacterIconBorderImage;
        [SerializeField] private Image[] ClassIconImages = new Image[4]; // Maximum of 4 classes
        [SerializeField] private TextMeshProUGUI[] ClassNameTexts = new TextMeshProUGUI[4]; // Maximum of 4 classes
        [SerializeField] private TextMeshProUGUI CharacterNameText;
        [SerializeField] private Image CharacterIconImage;
        [SerializeField] private TextMeshProUGUI CharacterPriceText;

        [SerializeField] private Image armorBarImage;
        [SerializeField] private Image healthBarImage;

        [SerializeField] private TextMeshProUGUI CharacterDescriptionText;
        [SerializeField] private Image[] CharacterItemIconImages = new Image[3];
        private D_Weapon characterWeapon => CharacterData.Weapon; // Single weapon
        private D_Item[] characterItems = new D_Item[2]; // Maximum of 2 items
        [SerializeField] private TextMeshProUGUI[] CharacterStatValueTexts = new TextMeshProUGUI[10]; // 10 stats
        public Stats Stats { get; private set; }

        [Header("Stat Display Configuration")]
        private StatType[] displayedStats = new StatType[]
        {
            StatType.Damage,
            StatType.Health,
            StatType.Armor,
            StatType.HPRegeneration,
            StatType.CritChance,
            StatType.Lifesteal,
            StatType.AttackSpeed,
            StatType.AttackRange,
            StatType.Dodge,
            StatType.Knockback
        };

        [Header("Class Display Settings")]

        [Header("Editor Tools")]
        [SerializeField] private bool autoUpdateInEditor = true;

        private void OnEnable()
        {
            if (CharacterSelectionManager.Instance != null)
            {
                CharacterSelectionManager.Instance.OnCharacterSelected += BuildCard;
            }
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            // Auto-update when data changes in editor
            if (autoUpdateInEditor && CharacterData != null)
            {
                UnityEditor.EditorApplication.delayCall += () => BuildCard();
            }
        }
#endif

        /// <summary>
        /// Build the card UI based on the character data
        /// </summary>
        public void BuildCard(D_Character characterData)
        {
            CharacterData = characterData;
            Character = null;
            if (CharacterData == null)
            {
                Debug.LogWarning("Card data is null! Cannot build card.");
                ClearCard();
                return;
            }

            SetupBasicInfo();
            SetupCharacterIcon();
            SetupClasses();
            SetupWeaponIcon();
            SetupItemIcons();
            SetupStats();
        }

        /// <summary>
        /// Build the card UI based on a Character reference (gets data from Inventory)
        /// </summary>
        public void BuildCard(Character characterRef)
        {
            Character = characterRef;
            if (Character == null || Character.EntityData == null)
            {
                Debug.LogWarning("Character or character data is null! Cannot build card.");
                ClearCard();
                return;
            }

            CharacterData = Character.EntityData;

            SetupBasicInfo();
            SetupCharacterIcon();
            SetupClasses();
            SetupWeaponAndItemsFromInventory();
            SetupStats();
            SetupHealthAndArmorBars();
        }

        /// <summary>
        /// Setup basic character information
        /// </summary>
        private void SetupBasicInfo()
        {
            // Set character name
            if (CharacterNameText != null)
            {
                CharacterNameText.text = CharacterData.CharacterName;
            }
            else
            {
                Debug.LogWarning("CharacterNameText is not assigned!");
            }

            // Set character price
            if (CharacterPriceText != null)
            {
                CharacterPriceText.text = CharacterData.CharactePrice.ToString();
            }
            else
            {
                Debug.LogWarning("CharacterPriceText is not assigned!");
            }

            // Set character description
            if (CharacterDescriptionText != null)
            {
                CharacterDescriptionText.text = CharacterData.CharacterDescription;
            }
            else
            {
                Debug.LogWarning("CharacterDescriptionText is not assigned!");
            }
        }

        /// <summary>
        /// Setup character icon
        /// </summary>
        private void SetupCharacterIcon()
        {
            if (CharacterIconImage != null)
            {
                if (CharacterData.CharacterIcon != null)
                {
                    CharacterIconImage.sprite = CharacterData.CharacterIcon;
                    CharacterIconImage.color = Color.white; // Ensure it's visible
                }
                else
                {
                    Debug.LogWarning($"Character icon is missing for: {CharacterData.CharacterName}");
                    CharacterIconImage.sprite = null;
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
            int classCount = CharacterData.CharacterClasses != null ? CharacterData.CharacterClasses.Count : 0;

            // Loop through all class slots (0-3)
            for (int i = 0; i < 4; i++)
            {
                bool shouldShow = i < classCount;

                // Handle individual class icon images
                if (ClassIconImages.Length > i && ClassIconImages[i] != null)
                {
                    ClassIconImages[i].gameObject.SetActive(shouldShow);

                    if (shouldShow && CharacterData.CharacterClasses[i].classIcon != null)
                    {
                        ClassIconImages[i].sprite = CharacterData.CharacterClasses[i].classIcon;
                        ClassIconImages[i].color = Color.white; // Ensure it's visible
                    }
                    else if (shouldShow)
                    {
                        Debug.LogWarning($"Class icon missing for class: {CharacterData.CharacterClasses[i].className}");
                    }
                }

                // Handle individual class name texts
                if (ClassNameTexts.Length > i && ClassNameTexts[i] != null)
                {
                    ClassNameTexts[i].gameObject.SetActive(shouldShow);

                    if (shouldShow)
                    {
                        ClassNameTexts[i].text = CharacterData.CharacterClasses[i].className;
                    }
                }
            }
        }

        /// <summary>
        /// Setup weapon icon from character's weapon (from D_Character data)
        /// </summary>
        private void SetupWeaponIcon()
        {
            // Setup weapon icon in the first character item slot
            if (CharacterItemIconImages.Length > 0 && CharacterItemIconImages[0] != null)
            {
                if (CharacterData.Weapon != null && CharacterData.Weapon.Icon != null)
                {
                    CharacterItemIconImages[0].sprite = CharacterData.Weapon.Icon;
                    CharacterItemIconImages[0].color = Color.white; // Ensure it's visible
                    CharacterItemIconImages[0].gameObject.SetActive(true);
                }
                else
                {
                    // No weapon or weapon has no icon
                    CharacterItemIconImages[0].sprite = null;
                    CharacterItemIconImages[0].gameObject.SetActive(false);
                    if (CharacterData.Weapon == null)
                        Debug.LogWarning($"No weapon assigned for character: {CharacterData.CharacterName}");
                    else
                        Debug.LogWarning($"Weapon icon missing for character: {CharacterData.CharacterName}");
                }
            }
            else
            {
                Debug.LogWarning("CharacterItemIconImages[0] is not assigned!");
            }
        }

        /// <summary>
        /// Setup item icons from character data (indices 1 and 2)
        /// </summary>
        private void SetupItemIcons()
        {
            // Hide item slots by default when using D_Character data
            for (int i = 1; i < CharacterItemIconImages.Length; i++)
            {
                if (CharacterItemIconImages[i] != null)
                {
                    CharacterItemIconImages[i].gameObject.SetActive(false);
                }
            }
        }

        /// <summary>
        /// Setup weapon and items from Character's Inventory component
        /// </summary>
        private void SetupWeaponAndItemsFromInventory()
        {
            if (Character == null)
            {
                Debug.LogWarning("Character reference is null!");
                return;
            }

            Inventory inventory = Character.Core.GetCoreComponent<Inventory>();
            if (inventory == null)
            {
                Debug.LogWarning("Inventory component not found on character!");
                return;
            }

            // Setup weapon icon (index 0)
            if (CharacterItemIconImages.Length > 0 && CharacterItemIconImages[0] != null)
            {
                D_Weapon weaponData = inventory.WeaponData;
                if (weaponData != null && weaponData.Icon != null)
                {
                    CharacterItemIconImages[0].sprite = weaponData.Icon;
                    CharacterItemIconImages[0].color = Color.white;
                    CharacterItemIconImages[0].gameObject.SetActive(true);
                }
                else
                {
                    CharacterItemIconImages[0].sprite = null;
                    CharacterItemIconImages[0].gameObject.SetActive(false);
                }
            }

            // Setup item icons (indices 1 and 2)
            for (int i = 0; i < 2 && i < inventory.ItemDatas.Length; i++)
            {
                int iconIndex = i + 1; // Items start at index 1
                if (CharacterItemIconImages.Length > iconIndex && CharacterItemIconImages[iconIndex] != null)
                {
                    D_Item itemData = inventory.ItemDatas[i];
                    if (itemData != null && itemData.ItemIcon != null)
                    {
                        CharacterItemIconImages[iconIndex].sprite = itemData.ItemIcon;
                        CharacterItemIconImages[iconIndex].color = Color.white;
                        CharacterItemIconImages[iconIndex].gameObject.SetActive(true);
                    }
                    else
                    {
                        CharacterItemIconImages[iconIndex].sprite = null;
                        CharacterItemIconImages[iconIndex].gameObject.SetActive(false);
                    }
                }
            }
        }

        /// <summary>
        /// Setup character stats values using the new stat system
        /// </summary>
        private void SetupStats()
        {
            // If Character reference exists (in-game), get current stats from Stats component
            if (Character != null)
            {
                Stats = Character.Core.GetCoreComponent<Stats>();
            }

            // Update stat text displays using the new stat system
            for (int i = 0; i < CharacterStatValueTexts.Length && i < displayedStats.Length; i++)
            {
                if (CharacterStatValueTexts[i] != null)
                {
                    float statValue;

                    // Get current stat value from Stats component if available (in-game)
                    if (Stats != null)
                    {
                        statValue = Stats.GetStatValue(displayedStats[i]);
                    }
                    // Otherwise get base value from CharacterData (main menu)
                    else
                    {
                        statValue = CharacterData.GetStatValue(displayedStats[i]);
                    }

                    CharacterStatValueTexts[i].text = FormatStatValue(displayedStats[i], statValue);
                    CharacterStatValueTexts[i].gameObject.SetActive(true);
                }
                else
                {
                    Debug.LogWarning($"CharacterStatValueTexts[{i}] is not assigned!");
                }
            }

            // Hide any unused stat slots
            for (int i = displayedStats.Length; i < CharacterStatValueTexts.Length; i++)
            {
                if (CharacterStatValueTexts[i] != null)
                {
                    CharacterStatValueTexts[i].gameObject.SetActive(false);
                }
            }
        }

        /// <summary>
        /// Format stat values appropriately based on stat type
        /// </summary>
        private string FormatStatValue(StatType statType, float value)
        {
            switch (statType)
            {
                // Percentage stats (always integer)
                case StatType.CritChance:
                case StatType.Lifesteal:
                case StatType.Dodge:
                case StatType.ArmorPenetration:
                    return $"{value:F0}%";

                // Attack Speed (always float with 1 decimal)
                case StatType.AttackSpeed:
                    return $"{value:F1}";

                // All other stats (integer)
                default:
                    return $"{value:F0}";
            }
        }

        /// <summary>
        /// Setup health and armor bars for in-game character
        /// </summary>
        private void SetupHealthAndArmorBars()
        {
            if (Character == null || Stats == null)
                return;

            // Subscribe to stat changes
            if (Stats.Health != null)
            {
                Stats.Health.OnCurrentValueChanged -= UpdateHealthBar;
                Stats.Health.OnCurrentValueChanged += UpdateHealthBar;
                UpdateHealthBar();
            }

            if (Stats.Armor != null)
            {
                Stats.Armor.OnCurrentValueChanged -= UpdateArmorBar;
                Stats.Armor.OnCurrentValueChanged += UpdateArmorBar;
                UpdateArmorBar();
            }
        }

        private void UpdateHealthBar()
        {
            if (Stats?.Health != null && healthBarImage != null)
            {
                float percentage = GetStatPercentage(Stats.Health);
                healthBarImage.fillAmount = percentage;
            }
        }

        private void UpdateArmorBar()
        {
            if (Stats?.Armor != null && armorBarImage != null)
            {
                float percentage = GetStatPercentage(Stats.Armor);
                armorBarImage.fillAmount = percentage;
            }
        }

        private float GetStatPercentage(Stat stat)
        {
            if (stat == null) return 0f;

            // If the stat has a cap, use MaxValue
            if (stat.HasCap && stat.MaxValue > 0)
            {
                return Mathf.Clamp01(stat.CurrentValue / stat.MaxValue);
            }

            // If no cap, use InitialValue as reference
            if (stat.InitialValue > 0)
            {
                return Mathf.Clamp01(stat.CurrentValue / stat.InitialValue);
            }

            // Fallback: if current value is positive, show as full
            return stat.CurrentValue > 0 ? 1f : 0f;
        }

        #region Context Menu Tools

        /// <summary>
        /// Build the card UI based on the character data
        /// </summary>
        [ContextMenu("Build Card")]
        public void BuildCard()
        {
            if (CharacterData == null)
            {
                Debug.LogWarning("Card data is null! Cannot build card.");
                ClearCard();
                return;
            }

            SetupBasicInfo();
            SetupCharacterIcon();
            SetupClasses();
            SetupWeaponIcon();
            SetupStats();
        }

        /// <summary>
        /// Clear all card data (useful when no data is assigned)
        /// </summary>
        [ContextMenu("Clear Card")]
        public void ClearCard()
        {
            // Clear text fields
            if (CharacterNameText != null)
                CharacterNameText.text = "";

            if (CharacterPriceText != null)
                CharacterPriceText.text = "";

            if (CharacterDescriptionText != null)
                CharacterDescriptionText.text = "";

            // Clear character icon
            if (CharacterIconImage != null)
                CharacterIconImage.sprite = null;

            // Clear weapon icon
            if (CharacterItemIconImages.Length > 0 && CharacterItemIconImages[0] != null)
            {
                CharacterItemIconImages[0].sprite = null;
                CharacterItemIconImages[0].gameObject.SetActive(false);
            }

            // Clear stat values
            for (int i = 0; i < CharacterStatValueTexts.Length; i++)
            {
                if (CharacterStatValueTexts[i] != null)
                {
                    CharacterStatValueTexts[i].text = "";
                    CharacterStatValueTexts[i].gameObject.SetActive(false);
                }
            }

            // Hide all class elements
            for (int i = 0; i < 4; i++)
            {
                if (ClassIconImages.Length > i && ClassIconImages[i] != null)
                {
                    ClassIconImages[i].gameObject.SetActive(false);
                    ClassIconImages[i].sprite = null;
                }

                if (ClassNameTexts.Length > i && ClassNameTexts[i] != null)
                {
                    ClassNameTexts[i].gameObject.SetActive(false);
                    ClassNameTexts[i].text = "";
                }
            }

            Debug.Log("Card cleared");
        }

        /// <summary>
        /// Validate that all required references are assigned
        /// </summary>
        [ContextMenu("Validate References")]
        public void ValidateReferences()
        {
            bool isValid = true;

            if (CharacterNameText == null)
            {
                Debug.LogError("CharacterNameText is not assigned!");
                isValid = false;
            }

            if (CharacterPriceText == null)
            {
                Debug.LogError("CharacterPriceText is not assigned!");
                isValid = false;
            }

            if (CharacterDescriptionText == null)
            {
                Debug.LogWarning("CharacterDescriptionText is not assigned!");
            }

            if (CharacterIconImage == null)
            {
                Debug.LogError("CharacterIconImage is not assigned!");
                isValid = false;
            }

            // Check weapon icon
            if (CharacterItemIconImages.Length == 0 || CharacterItemIconImages[0] == null)
            {
                Debug.LogWarning("CharacterItemIconImages[0] (weapon icon) is not assigned!");
            }

            // Check stat value texts
            for (int i = 0; i < CharacterStatValueTexts.Length; i++)
            {
                if (CharacterStatValueTexts[i] == null)
                {
                    Debug.LogWarning($"CharacterStatValueTexts[{i}] is not assigned!");
                }
            }

            // Check class arrays
            for (int i = 0; i < 4; i++)
            {
                if (ClassIconImages.Length <= i || ClassIconImages[i] == null)
                {
                    Debug.LogWarning($"ClassIconImages[{i}] is not assigned!");
                }

                if (ClassNameTexts.Length <= i || ClassNameTexts[i] == null)
                {
                    Debug.LogWarning($"ClassNameTexts[{i}] is not assigned!");
                }
            }

            if (isValid)
            {
                Debug.Log("All required references are properly assigned!");
            }
        }

        /// <summary>
        /// Get debug information about the current card state
        /// </summary>
        [ContextMenu("Debug Card Info")]
        public void DebugCardInfo()
        {
            if (CharacterData == null)
            {
                Debug.Log("No card data assigned");
                return;
            }

            Debug.Log($"=== Card Debug Info ===");
            Debug.Log($"Character Name: {CharacterData.CharacterName}");
            Debug.Log($"Character Price: {CharacterData.CharactePrice}");
            Debug.Log($"Character Description: {CharacterData.CharacterDescription}");
            Debug.Log($"Has Icon: {CharacterData.CharacterIcon != null}");

            // Debug stats
            Debug.Log("=== Stat Values ===");
            for (int i = 0; i < displayedStats.Length; i++)
            {
                StatType statType = displayedStats[i];
                float value = CharacterData.GetStatValue(statType);
                Debug.Log($"  {statType}: {FormatStatValue(statType, value)}");
            }

            if (CharacterData.CharacterClasses != null)
            {
                Debug.Log($"Number of Classes: {CharacterData.CharacterClasses.Count}");
                for (int i = 0; i < CharacterData.CharacterClasses.Count; i++)
                {
                    var classData = CharacterData.CharacterClasses[i];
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

            if (CharacterNameText == null)
                CharacterNameText = transform.Find("CharacterName")?.GetComponent<TextMeshProUGUI>();

            if (CharacterPriceText == null)
                CharacterPriceText = transform.Find("CharacterPrice")?.GetComponent<TextMeshProUGUI>();

            if (CharacterIconImage == null)
                CharacterIconImage = transform.Find("CharacterIcon")?.GetComponent<Image>();

            // Try to find class elements
            for (int i = 0; i < 4; i++)
            {
                if (ClassIconImages[i] == null)
                    ClassIconImages[i] = transform.Find($"Class{i}/ClassIcon")?.GetComponent<Image>();

                if (ClassNameTexts[i] == null)
                    ClassNameTexts[i] = transform.Find($"Class{i}/ClassName")?.GetComponent<TextMeshProUGUI>();
            }

            Debug.Log("Auto-assignment complete. Check references and run Validate References.");
        }

        /// <summary>
        /// Configure which stats are displayed and in what order
        /// </summary>
        [ContextMenu("Reset Displayed Stats to Default")]
        public void ResetDisplayedStatsToDefault()
        {
            displayedStats = new StatType[]
            {
                StatType.Damage,
                StatType.Health,
                StatType.Armor,
                StatType.HPRegeneration,
                StatType.CritChance,
                StatType.Lifesteal,
                StatType.AttackSpeed,
                StatType.AttackRange,
                StatType.Dodge,
                StatType.Knockback
            };

            Debug.Log("Displayed stats reset to default configuration");
        }

        #endregion

        private void OnDisable()
        {
            if (CharacterSelectionManager.Instance != null)
            {
                CharacterSelectionManager.Instance.OnCharacterSelected -= BuildCard;
            }

            // Unsubscribe from stat changes
            if (Stats != null)
            {
                if (Stats.Health != null)
                {
                    Stats.Health.OnCurrentValueChanged -= UpdateHealthBar;
                }

                if (Stats.Armor != null)
                {
                    Stats.Armor.OnCurrentValueChanged -= UpdateArmorBar;
                }
            }
        }
    }
}
using Powerfish.ClassSystem;
using Powerfish.CoreSystem.CoreComponents;
using Powerfish.CoreSystem.StatSystem;
using Powerfish.EntitySystem.Data;
using Powerfish.UnlockingSystem;
using Powerfish.WeaponSystem.Data;
using System.Collections.Generic;
using UnityEngine;

namespace Powerfish.EntitySystem.Character.Data
{
    [CreateAssetMenu(fileName = "D_Character", menuName = "Data/Entity Data/Character Data")]
    public class D_Character : D_Entity
    {
        // Rarity color constants
        public static readonly Color CommonColor = new Color(0.6037736f, 0.6037736f, 0.6037736f, 0.6392157f); // Gray #9A9A9A
        public static readonly Color RareColor = new Color(0f, 0.6603774f, 0.1172345f, 0.6313726f); // Green #00A81E
        public static readonly Color EpicColor = new Color(0f, 0.530467f, 0.7058824f, 1f); // Blue #0087B4
        public static readonly Color LegendaryColor = new Color(1.0f, 0.9445847f, 0.5333334f, 1f); // Gold #FFF100
        public static readonly Color LockedBackgroundColor = new Color(0.1981132f, 0.1981132f, 0.1981132f, 1f); // Dark #333333
        public static readonly Color LockedCharacterHintColor = new Color(0f, 0f, 0f, 0.8235294f); // Black #000000

        [field: Header("Card Data")]
        [field: SerializeField] public Character CharacterPrefab { get; private set; }
        [field: SerializeField] public Sprite CharacterIcon { get; private set; }
        [field: SerializeField] public string CharacterName { get; private set; }
        [field: SerializeField, TextArea(3, 5)] public string CharacterDescription { get; private set; }
        [field: SerializeField] public bool IsUnlocked { get; private set; } = false;
        [field: SerializeField] public CharacterRarity CharacterRarity { get; private set; } = CharacterRarity.Common;
        [field: SerializeField] public List<D_ClassEffect> CharacterClasses { get; private set; }

        // Event for when character is unlocked
        public System.Action<D_Character> OnCharacterUnlocked;

        /*
         * Total price of the star level character formula: (base price * (required same star level character amount to merge)^(StarLevel - 1)))
         * required same star level character amount to merge = 3
         * 1 Star = base price * 1
         * 2 Star = base price * 3
         * 3 Star = base price * 9
         * 4 Star = base price * 27
         * 5 Star = base price * 81
         Total character needed to reach star level n = (required same star level character amount to merge)^(n - 1)
         * 1 Star = 1
         * 2 Star = 3
         * 3 Star = 9
         * 4 Star = 27
         * 5 Star = 81
         */
        public int CharactePrice
        {
            get => (int)CharacterRarity;
            private set => CharacterRarity = (CharacterRarity)value;
        }

        /// <summary>
        /// Get the color associated with this character's rarity
        /// </summary>
        public Color GetRarityColor()
        {
            return CharacterRarity switch
            {
                CharacterRarity.Common => CommonColor,
                CharacterRarity.Rare => RareColor,
                CharacterRarity.Epic => EpicColor,
                CharacterRarity.Legendary => LegendaryColor,
                _ => Color.white
            };
        }
        

        [Header("Weapon")]
        public D_Weapon Weapon;

        [Header("Combat Settings")]
        public LayerMask EnemyLayer;
        public LayerMask BenchedCharacterLayer => LayerMask.GetMask("BenchedCharacter");
        public float DetectionRange = 20f;

        [Header("Character Stats")]
        [SerializeField] private List<Stat> characterStats = new List<Stat>();


        /// <summary>
        /// Gets all stats configured for this character
        /// </summary>
        public List<Stat> GetAllStats()
        {
            return new List<Stat>(characterStats);
        }


        /// <summary>
        /// Gets a specific stat by type, returns null if not found
        /// </summary>
        public Stat GetStat(StatType statType)
        {
            return characterStats.Find(stat => stat != null && stat.StatType == statType);
        }


        /// <summary>
        /// Checks if this character has a specific stat configured
        /// </summary>
        public bool HasStat(StatType statType)
        {
            return characterStats.Exists(stat => stat != null && stat.StatType == statType);
        }


        /// <summary>
        /// Gets stat value safely, returns 0 if stat doesn't exist
        /// </summary>
        public float GetStatValue(StatType statType)
        {
            var stat = GetStat(statType);
            return stat?.InitialValue ?? 0f;
        }

        public void SetUnlock(bool unlock)
        {
            bool wasLocked = !IsUnlocked;
            IsUnlocked = unlock;

            // Trigger event if character was just unlocked
            if (unlock && wasLocked)
            {
                OnCharacterUnlocked?.Invoke(this);
            }
        }
    }

    public enum CharacterRarity
    {
        Common = 1,
        Rare = 2,
        Epic = 3,
        Legendary = 4
    }

    public enum StarLevel
    {
        OneStar = 1,
        TwoStar = 2,
        ThreeStar = 3,
        FourStar = 4
    }
}
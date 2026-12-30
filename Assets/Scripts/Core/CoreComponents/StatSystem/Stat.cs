using Powerfish.CoreSystem.CoreComponents;
using System;
using UnityEngine;

namespace Powerfish.CoreSystem.StatSystem
{
    /// <summary>
    /// Represents a single stat (e.g., Health, Damage) with optional upper cap,
    /// safe clamping, runtime modification support, and change/zero events.
    /// </summary>
    [Serializable]
    public class Stat
    {
        /// <summary>
        /// Fired when CurrentValue becomes 0 or less (after clamping this means exactly 0).
        /// </summary>
        public event Action OnCurrentValueZero;

        /// <summary>
        /// Fired every time CurrentValue actually changes (after clamping).
        /// </summary>
        public event Action OnCurrentValueChanged;

        [SerializeField] private StatType statType;

        /// <summary>
        /// If true, CurrentValue is clamped to [0, MaxValue].
        /// If false, CurrentValue is clamped to [0, +infinity) (no upper bound).
        /// </summary>
        [SerializeField] private bool hasCap = true;

        /// <summary>
        /// The maximum allowed value when HasCap is true.
        /// Note: Ignored when HasCap is false (see MaxValue property docs).
        /// </summary>
        [SerializeField] private float maxValue;

        /// <summary>
        /// The base value for this stat before runtime modifications.
        /// Used by Initialize() together with ModifyValue.
        /// </summary>
        [SerializeField] private float initialValue;

        /// <summary>
        /// The current runtime value (clamped as per HasCap).
        /// Prefer using the CurrentValue property to set, so clamping and events apply.
        /// </summary>
        [SerializeField] private float currentValue;

        /// <summary>
        /// A persistent modifier applied on top of InitialValue.
        /// When this value changes, only the delta is applied to CurrentValue
        /// to preserve other adjustments (e.g., damage taken or healing).
        /// </summary>
        [SerializeField] private float modifyValue = 0;

        /// <summary>
        /// Star level multipliers for levels 2-4. Only used for character entities.
        /// [0] = 2-star multiplier, [1] = 3-star multiplier, [2] = 4-star multiplier
        /// 1-star uses base InitialValue (no multiplier)
        /// </summary>
        [SerializeField] private float[] starLevelMultipliers = new float[3] { 1.2f, 1.5f, 2.0f };

        /// <summary>
        /// The kind of stat (e.g., Health, Damage, Speed).
        /// </summary>
        public StatType StatType => statType;

        /// <summary>
        /// Whether the stat is capped at MaxValue.
        /// </summary>
        public bool HasCap
        {
            get => hasCap;
            set => hasCap = value;
        }

        /// <summary>
        /// Maximum allowed value when HasCap is true.
        /// When HasCap is false, this getter returns 100 (for UI/consistency),
        /// but it is not used for clamping (only a lower bound of 0 is enforced).
        /// </summary>
        public float MaxValue
        {
            get => hasCap ? maxValue : 100;
            set => maxValue = value;
        }

        /// <summary>
        /// Base value used together with ModifyValue by Initialize().
        /// </summary>
        public float InitialValue
        {
            get => initialValue;
            set => initialValue = value;
        }

        /// <summary>
        /// Current runtime value of the stat.
        /// - If HasCap is true, the value is clamped to [0, MaxValue].
        /// - If HasCap is false, the value is clamped to [0, +infinity).
        /// Triggers OnCurrentValueChanged when the effective value changes.
        /// Triggers OnCurrentValueZero if the resulting value is 0.
        /// </summary>
        public float CurrentValue
        {
            get => currentValue;
            set
            {
                // Apply appropriate clamping based on HasCap
                float targetValue = value;
                float clampedValue = hasCap ? Mathf.Clamp(targetValue, 0, MaxValue) : Mathf.Max(targetValue, 0);

                // No event spam if value did not effectively change
                if (Mathf.Approximately(currentValue, clampedValue)) return;

                currentValue = clampedValue;

                // Notify listeners that the value changed
                OnCurrentValueChanged?.Invoke();

                // If the value reached zero, signal it
                if (currentValue <= 0f)
                {
                    OnCurrentValueZero?.Invoke();
                }
            }
        }

        /// <summary>
        /// A persistent modifier:
        /// - Conceptually, CurrentValue = (InitialValue + ModifyValue) + other runtime changes.
        /// - When ModifyValue changes, only the difference (delta) is applied to CurrentValue.
        ///   This preserves any other adjustments already applied (e.g., damage, healing).
        /// Clamping is handled by the CurrentValue setter.
        /// </summary>
        public float ModifyValue
        {
            get => modifyValue;
            set
            {
                if (Mathf.Approximately(modifyValue, value)) return;

                float delta = value - modifyValue;
                modifyValue = value;

                // Apply only the delta so we keep other runtime adjustments intact.
                // Cap enforcement is handled by the CurrentValue setter.
                CurrentValue = currentValue + delta;
            }
        }

        /// <summary>
        /// Star level multipliers array for 2-4 stars. Only used for character entities.
        /// </summary>
        public float[] StarLevelMultipliers
        {
            get => starLevelMultipliers;
            set => starLevelMultipliers = value ?? new float[4] { 1.2f, 1.5f, 2.0f, 2.2f };
        }

        /// <summary>
        /// Gets the initial value multiplied by star level (1-4). 1-star returns base InitialValue.
        /// </summary>
        public float GetStarLevelValue(int starLevel)
        {
            if (starLevel <= 1) return initialValue; // 1-star uses base value
            if (starLevel > 5) return initialValue; // Invalid star level
            return initialValue * starLevelMultipliers[starLevel - 2]; // 2-star is index 0, 3-star is index 1, etc.
        }

        /// <summary>
        /// Gets the multiplier for a specific star level (1-4). 1-star returns 1.0f (base).
        /// </summary>
        public float GetStarLevelMultiplier(int starLevel)
        {
            if (starLevel <= 1) return 1.0f; // 1-star uses base multiplier
            if (starLevel > 4) return 1.0f; // Invalid star level
            return starLevelMultipliers[starLevel - 2]; // 2-star is index 0, 3-star is index 1, etc.
        }

        /// <summary>
        /// Creates a stat of the given type.
        /// </summary>
        public Stat(StatType type)
        {
            statType = type;
        }

        public void Initialize() => CurrentValue = initialValue + modifyValue;

        public void Increase(float amount) => CurrentValue += amount;
        public void Decrease(float amount) => CurrentValue -= amount;
    }
}

using Powerfish.CoreSystem.CoreComponents;
using UnityEngine;

namespace Powerfish.ClassSystem.Effects
{
    public abstract class ClassEffect : MonoBehaviour
    {
        protected ClassHolder ClassHolder;
        protected int classLevel = -1;
        protected D_ClassEffect associatedClass;
        private bool isInitialized = false;

        public virtual void Initialize(D_ClassEffect classData)
        {
            associatedClass = classData;

            // Subscribe to events immediately
            if (ClassTracker.Instance != null)
            {
                ClassTracker.Instance.OnClassCountChanged += HandleClassCountChanged;
            }

            // Mark as initialized but don't update level yet
            isInitialized = true;
        }

        protected virtual void Awake()
        {
            ClassHolder = GetComponent<ClassHolder>();
        }

        /// <summary>
        /// Initializes the class level using the current count of the associated class.
        /// </summary>
        /// <remarks>This method retrieves the current count of the associated class from the <see
        /// cref="ClassTracker"/>  and updates the class level accordingly. The method does nothing if the instance is
        /// not initialized  or if the associated class is null.</remarks>
        public void InitializeWithCurrentCount()
        {
            if (!isInitialized || associatedClass == null) return;

            // Only initialize with effects if character is on the board
            if (!ClassHolder.IsCharacterOnBoard())
            {
                // Ensure no effects are applied
                if (classLevel >= 0)
                {
                    RemoveEffect(classLevel);
                    classLevel = -1;
                }
                return;
            }

            int currentCount = ClassTracker.Instance.GetClassCount(associatedClass);
            UpdateClassLevel(currentCount);
        }

        protected virtual void Start() { }
        protected virtual void Update() { }

        private void HandleClassCountChanged(D_ClassEffect classData, int newCount)
        {
            if (associatedClass != classData || !isInitialized) return;

            // Only apply effects if this character is on the board (registered with tracker)
            if (!ClassHolder.IsCharacterOnBoard())
            {
                // Remove any existing effects since character is not on board
                if (classLevel >= 0)
                {
                    RemoveEffect(classLevel);
                    classLevel = -1;
                }
                return;
            }

            UpdateClassLevel(newCount);
        }

        protected virtual void UpdateClassLevel(int classCount)
        {
            var effectData = GetEffectData();
            if (effectData == null) return;

            int newLevel = GetActiveThresholdLevel(classCount);

            if (newLevel != classLevel)
            {
                if (classLevel >= 0)
                {
                    RemoveEffect(classLevel);
                }

                classLevel = newLevel;

                if (classLevel >= 0)
                {
                    ApplyEffect(classLevel);
                }
            }
        }

        protected abstract int GetActiveThresholdLevel(int classCount);
        protected abstract EffectDependency GetEffectData();
        protected abstract void ApplyEffect(int level);
        protected abstract void RemoveEffect(int level);

        protected virtual void OnDestroy()
        {
            if (ClassTracker.Instance != null)
            {
                ClassTracker.Instance.OnClassCountChanged -= HandleClassCountChanged;
            }
        }
    }


    public abstract class ClassEffect<T1, T2> : ClassEffect
        where T1 : EffectDependency<T2>
        where T2 : ThresholdData
    {
        protected T1 CurrentEffectDependency;
        protected T2 CurrentThresholdData;

        /// <summary>
        /// Get the associated effect data from the associated class data of the component.
        /// </summary>
        protected override EffectDependency GetEffectData()
        {
            if (CurrentEffectDependency == null && associatedClass != null)
            {
                CurrentEffectDependency = associatedClass.GetEffectDependency<T1>();
            }
            return CurrentEffectDependency;
        }

        /// <summary>
        /// Gets the highest threshold level that is active based on class count.
        /// </summary>
        protected override int GetActiveThresholdLevel(int classCount)
        {
            if (CurrentEffectDependency == null) return -1;

            var thresholdData = CurrentEffectDependency.GetAllThresholdData();
            if (thresholdData == null) return -1;

            int activeLevel = -1;
            for (int i = 0; i < thresholdData.Length; i++)
            {
                if (classCount >= thresholdData[i].RequiredCount)
                {
                    activeLevel = i;
                }
            }

            return activeLevel;
        }


        /// <summary>
        /// Updates the CurrentThresholdData and applies the effect for the given level.
        /// </summary>
        protected override void ApplyEffect(int level)
        {
            if (CurrentEffectDependency == null) return;

            CurrentThresholdData = CurrentEffectDependency.GetThresholdData(level);
            if (CurrentThresholdData != null)
            {
                ApplyThresholdEffect();
            }
        }


        /// <summary>
        /// Nulls out the CurrentThresholdData and removes the effect for the given level.
        /// </summary>
        protected override void RemoveEffect(int level)
        {
            if (CurrentThresholdData != null)
            {
                RemoveThresholdEffect();
                CurrentThresholdData = null;
            }
        }


        protected abstract void ApplyThresholdEffect();
        protected abstract void RemoveThresholdEffect();
    }

}

using System;
using UnityEngine;

namespace Powerfish.UnlockingSystem.Conditions
{
    public class UnlockCondition : MonoBehaviour, ICheckCondition
    {
        public UnlockingController UnlockingController { get; private set; }
        [field: SerializeField] public D_UnlockCondition UnlockConditionData { get; protected set; }

        protected event Action<UnlockCondition> OnConditionCheck;

        protected bool isConditionMet = false;


        private void Awake()
        {
            UnlockingController = GetComponentInParent<UnlockingController>();

            if (UnlockingController == null)
            {
                Debug.LogError("There is no UnlockingManager in the parent!");
            }

            UnlockingController.AddUnlockCondition(this);
        }

        public virtual void Initialize()
        {
            OnConditionCheck += UnlockingController.CheckCondition;
        }

        public virtual void CheckCondition()
        {
            if (UnlockConditionData.IsConditionDone)
            {
                gameObject.SetActive(false);
            }
        }

        protected virtual void RaiseConditionCheck()
        {
            OnConditionCheck?.Invoke(this);
        }

        /// <summary>
        /// Call this when the unlock condition is met to unlock the character
        /// </summary>
        protected void UnlockCharacter()
        {
            if (UnlockConditionData == null)
            {
                Debug.LogError("UnlockConditionData is null!");
                return;
            }

            if (UnlockConditionData.UnlockingCharacterData == null)
            {
                Debug.LogError("UnlockingCharacterData is null in UnlockConditionData!");
                return;
            }

            // Mark condition as done
            UnlockConditionData.SetConditionDone(true);

            // Unlock the character
            UnlockConditionData.UnlockingCharacterData.SetUnlock(true);

            Debug.Log($"Character unlocked: {UnlockConditionData.UnlockingCharacterData.CharacterName}");

            // Disable this condition checker
            gameObject.SetActive(false);
        }
    }
}

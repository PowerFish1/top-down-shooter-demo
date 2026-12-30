using Powerfish.UnlockingSystem.Conditions;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Powerfish.UnlockingSystem
{
    public class UnlockingController : MonoBehaviour
    {
        private readonly List<UnlockCondition> UnlockConditions = new List<UnlockCondition>();

        private void Start()
        {
            foreach (UnlockCondition condition in UnlockConditions)
            {
                condition.Initialize();
            }
        }

        private void Update()
        {
            // CheckCondition();
        }

        #region Public Methods
        public void AddUnlockCondition(UnlockCondition condition)
        {
            if (!UnlockConditions.Contains(condition))
            {
                UnlockConditions.Add(condition);
            }
        }

        public T GetUnlockCondition<T>() where T : UnlockCondition
        {
            var cond = UnlockConditions.OfType<T>().FirstOrDefault();
            if (cond)
            {
                return cond;
            }

            cond = GetComponentInChildren<T>();

            if (cond)
            {
                return cond;
            }

            Debug.LogWarning($"{typeof(T)} not found in UnlockingManager");
            return null;
        }

        public T GetUnlockCondition<T>(ref T condition) where T : UnlockCondition
        {
            condition = GetUnlockCondition<T>();
            return condition;
        }
        #endregion

        private void CheckCondition()
        {
            foreach (UnlockCondition condition in UnlockConditions)
            {
                condition.CheckCondition();
            }
        }

        public void CheckCondition(UnlockCondition condition)
        {
            Debug.Log($"Checking condition: {condition.name}");

            if (UnlockConditions.Contains(condition))
            {
                condition.CheckCondition();
            }
        }
    }
}

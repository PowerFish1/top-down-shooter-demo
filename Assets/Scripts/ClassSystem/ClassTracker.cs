using Powerfish.CoreSystem.CoreComponents;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Powerfish.ClassSystem
{
    public class ClassTracker : MonoBehaviour
    {
        public static ClassTracker Instance { get; private set; }

        private Dictionary<D_ClassEffect, int> classCountsDictionary = new Dictionary<D_ClassEffect, int>();
        private List<ClassHolder> registeredHoldersList = new List<ClassHolder>();

        // Track how many instances of each character type exist for each class
        private Dictionary<D_ClassEffect, Dictionary<EntitySystem.Character.Data.D_Character, int>> characterInstancesByClass = new Dictionary<D_ClassEffect, Dictionary<EntitySystem.Character.Data.D_Character, int>>();

        public event Action<D_ClassEffect, int> OnClassCountChanged;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// Registers a ClassHolder and updates class counts in the dictionary accordingly for activation class effect purposes.
        /// Only increments count if this is a new unique character type for the class.
        /// </summary>
        public void RegisterClassHolder(ClassHolder holder)
        {
            if (!registeredHoldersList.Contains(holder))
            {
                registeredHoldersList.Add(holder);

                // Get character data
                var characterData = holder.Character?.EntityData as EntitySystem.Character.Data.D_Character;
                if (characterData == null) return;

                foreach (var classData in holder.ClassesList)
                {
                    IncrementClassCount(classData, characterData);
                }
            }
        }


        /// <summary>
        /// Unregisters a ClassHolder and updates class counts accordingly for deactivation class effect purposes.
        /// Only decrements count if no other instances of this character type remain for the class.
        /// </summary>
        public void UnregisterClassHolder(ClassHolder holder)
        {
            if (registeredHoldersList.Remove(holder))
            {
                // Get character data
                var characterData = holder.Character?.EntityData as EntitySystem.Character.Data.D_Character;
                if (characterData == null) return;

                foreach (var classData in holder.ClassesList)
                {
                    DecrementClassCount(classData, characterData);
                }
            }
        }


        /// <summary>
        /// If the new class is added to a holder, increments its count in the dictionary.
        /// </summary>
        public void NotifyClassAdded(D_ClassEffect classData, ClassHolder holder)
        {
            var characterData = holder.Character?.EntityData as EntitySystem.Character.Data.D_Character;
            if (characterData != null)
            {
                IncrementClassCount(classData, characterData);
            }
        }


        /// <summary>
        /// If the class is removed from a holder, decrements its count in the dictionary.
        /// </summary>
        public void NotifyClassRemoved(D_ClassEffect classData, ClassHolder holder)
        {
            var characterData = holder.Character?.EntityData as EntitySystem.Character.Data.D_Character;
            if (characterData != null)
            {
                DecrementClassCount(classData, characterData);
            }
        }


        /// <summary>
        /// Gets the current count of holders that have the specified class.
        /// </summary>
        public int GetClassCount(D_ClassEffect classData)
        {
            return classCountsDictionary.TryGetValue(classData, out var count) ? count : 0;
        }


        /// <summary>
        /// Increments the count of unique character types that have the specified class.
        /// Only increments class count if this is the FIRST instance of this character type.
        /// </summary>
        private void IncrementClassCount(D_ClassEffect classData, EntitySystem.Character.Data.D_Character characterData)
        {
            if (!characterInstancesByClass.ContainsKey(classData))
            {
                characterInstancesByClass[classData] = new Dictionary<EntitySystem.Character.Data.D_Character, int>();
            }

            var instancesDict = characterInstancesByClass[classData];

            // Check if this is the first instance
            bool isFirstInstance = !instancesDict.ContainsKey(characterData) || instancesDict[characterData] == 0;

            // Increment instance count
            if (!instancesDict.ContainsKey(characterData))
                instancesDict[characterData] = 0;
            instancesDict[characterData]++;

            // Only increment class count for the first instance
            if (isFirstInstance)
            {
                if (!classCountsDictionary.ContainsKey(classData))
                    classCountsDictionary[classData] = 0;

                classCountsDictionary[classData]++;
                OnClassCountChanged?.Invoke(classData, classCountsDictionary[classData]);
            }
        }


        /// <summary>
        /// Decrements the count of unique character types that have the specified class.
        /// Only decrements class count when the LAST instance of this character type is removed.
        /// </summary>
        private void DecrementClassCount(D_ClassEffect classData, EntitySystem.Character.Data.D_Character characterData)
        {
            if (!characterInstancesByClass.ContainsKey(classData))
                return;

            var instancesDict = characterInstancesByClass[classData];
            if (!instancesDict.ContainsKey(characterData))
                return;

            // Decrement instance count
            instancesDict[characterData]--;

            // Only decrement class count when last instance is removed
            bool isLastInstance = instancesDict[characterData] <= 0;
            if (isLastInstance)
            {
                instancesDict.Remove(characterData);

                if (classCountsDictionary.ContainsKey(classData))
                {
                    classCountsDictionary[classData] = Math.Max(0, classCountsDictionary[classData] - 1);
                    OnClassCountChanged?.Invoke(classData, classCountsDictionary[classData]);
                }
            }
        }


        /// <summary>
        /// Returns a copy of the entire class counts dictionary.
        /// </summary>
        public Dictionary<D_ClassEffect, int> GetAllClassCounts()
        {
            return new Dictionary<D_ClassEffect, int>(classCountsDictionary);
        }
    }
}

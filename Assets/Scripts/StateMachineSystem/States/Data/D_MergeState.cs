using Powerfish.EntitySystem;
using Powerfish.EntitySystem.Data;
using System.Collections.Generic;
using UnityEngine;

namespace Powerfish.StateMachineSystem.States.Data
{
    [CreateAssetMenu(fileName = "D_MergeState", menuName = "Data/State Data/Merge State Data")]
    public class D_MergeState : ScriptableObject
    {
        [Header("Merge State")]
        public float mergeTime = 1.5f;
        [field: SerializeField] public List<EntityMergePair> CompatibleEntityMergePairs { get; set; }
    }


    /// <summary>
    /// This class is for serializing a list of EntityMergePair in the inspector.
    /// </summary>
    [System.Serializable]
    public class EntityMergePair
    {
        public EntityType EntityToMergeWith;
        public EntityType EntityAfterMerge;

        public EntityMergePair(EntityType key, EntityType value)
        {
            this.EntityToMergeWith = key;
            this.EntityAfterMerge = value;
        }
    }
}

using UnityEngine;

namespace Powerfish.StateMachineSystem.States.Data
{
    [CreateAssetMenu(fileName = "D_PatrolState", menuName = "Data/State Data/Patrol State Data")]
    public class D_PatrolState : ScriptableObject
    {
        [Header("Patrol State")]
        public float PatrolSpeed = 10f;
        public float MinPatrolTime = 3f;
        public float MaxPatrolTime = 6f;
    }
}

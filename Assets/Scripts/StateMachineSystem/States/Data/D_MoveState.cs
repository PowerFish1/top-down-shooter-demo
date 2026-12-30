using UnityEngine;

namespace Powerfish.StateMachineSystem.States.Data
{
    [CreateAssetMenu(fileName = "D_MoveState", menuName = "Data/State Data/Move State Data")]
    public class D_MoveState : ScriptableObject
    {
        [Header("Move State")]
        public float MovementVelocity = 10f;
    }
}

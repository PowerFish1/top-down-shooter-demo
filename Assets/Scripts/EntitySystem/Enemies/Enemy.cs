using Powerfish.CombatSystem;
using Powerfish.CoreSystem;
using Powerfish.CoreSystem.CoreComponents;
using Powerfish.EntitySystem.Enemy.Data;
using Powerfish.StateMachineSystem;
using Powerfish.StateMachineSystem.States.Data;
using UnityEngine;

namespace Powerfish.EntitySystem.Enemy
{
    public abstract class Enemy : Entity
    {
        public Transform ClosestCharacterTransform { get; protected set; }

        #region State Datas
        [SerializeField] public D_AttackState AttackData;
        [SerializeField] public D_DeadState DeadData;
        [SerializeField] public D_IdleState IdleData;
        #endregion

        public new D_Enemy EntityData
        {
            get => base.EntityData as D_Enemy;
            protected set => base.EntityData = value;
        }

        /// <summary>
        /// Find the closest character and set ClosestCharacterTransform
        /// </summary>
        public void FindClosestCharacter()
        {
            GameObject[] playerObjects = GameObject.FindGameObjectsWithTag("Character");

            if (playerObjects.Length == 0)
            {
                ClosestCharacterTransform = null;
                return;
            }

            Transform closestPlayer = null;
            float closestDistance = float.MaxValue;

            foreach (GameObject player in playerObjects)
            {
                // Skip inactive players (object pooling compatibility)
                if (!player.activeInHierarchy)
                    continue;

                float distance = Vector2.Distance(transform.position, player.transform.position);

                if (distance <= closestDistance)
                {
                    closestDistance = distance;
                    closestPlayer = player.transform;
                }
            }

            if (closestPlayer != null)
            {
                ClosestCharacterTransform = closestPlayer;
            }
            else
            {
                ClosestCharacterTransform = null;
            }
        }


        /// <summary>
        /// Returns a normalized direction vector pointing from the enemy to the closest character
        /// </summary>
        public virtual Vector2 CheckWhichDirectionIsClosestCharacter()
        {
            if (ClosestCharacterTransform == null || !ClosestCharacterTransform.gameObject.activeInHierarchy)
                return Vector2.zero;

            return (ClosestCharacterTransform.position - transform.position).normalized;
        }


        /// <summary>
        /// Check if the closest character is within attack range
        /// </summary>
        public virtual bool CheckIsCharacterInAttackRange()
        {
            if (ClosestCharacterTransform == null || !ClosestCharacterTransform.gameObject.activeInHierarchy)
                return false;

            float distance = Vector2.Distance(transform.position, ClosestCharacterTransform.position);

            return distance <= Stats.AttackRange.CurrentValue;
        }


        /// <summary>
        /// Rotate the enemy to face the closest character
        /// </summary>
        public virtual void RotateTowardsClosestCharacter()
        {
            if (ClosestCharacterTransform == null || !ClosestCharacterTransform.gameObject.activeInHierarchy || EntityData == null)
                return;

            Vector2 directionToPlayer = CheckWhichDirectionIsClosestCharacter();
            RotateTowardsDirection(directionToPlayer);
        }


        protected override void OnDrawGizmosSelected()
        {
            base.OnDrawGizmosSelected();

            // Draw attack range from stats (red circle around entity)
            float attackRange = Application.isPlaying ? Stats.AttackRange.CurrentValue : EntityData.GetStat(StatType.AttackRange).InitialValue;
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);

            // Draw attack position sphere at the edge of attack range in facing direction
            Vector2 facingDir = Application.isPlaying ? Movement.FacingDirection : EntityData.DefaultFacingDirection;
            Vector3 attackPosition = transform.position + (Vector3)(facingDir * attackRange);
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(attackPosition, AttackData.AttackRadius);
        }
       
    }
}
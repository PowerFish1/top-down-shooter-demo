using Powerfish.CoreSystem;
using Powerfish.CoreSystem.CoreComponents;
using Powerfish.EntitySystem.Data;
using Powerfish.ObjectPoolSystem;
using Powerfish.StateMachineSystem;
using System;
using UnityEngine;

namespace Powerfish.EntitySystem
{
    public abstract class Entity : MonoBehaviour
    {
        public Core Core { get; protected set; }
        public Animator Animator { get; protected set; }
        public Rigidbody2D Rigidbody2D { get; protected set; }
        public StateMachine StateMachine { get; protected set; }

        public event Action OnAnimationTrigger;
        public event Action OnAnimationFinishTrigger;

        // Most used components cached for better performance
        public Death Death { get; private set; }
        public Stats Stats { get; private set; }
        public Movement Movement { get; private set; }

        [field: Header("Entity Data")]
        [field: SerializeField] public D_Entity EntityData { get; protected set; }
        
        protected virtual void OnEnable()
        {
            Initialize();
        }

        protected virtual void Awake()
        {
            Core = GetComponentInChildren<Core>();

            Rigidbody2D = GetComponent<Rigidbody2D>();
            Animator = GetComponent<Animator>();

            StateMachine = new StateMachine();

            Death = Core.GetCoreComponent<Death>();
            Stats = Core.GetCoreComponent<Stats>();
            Movement = Core.GetCoreComponent<Movement>();
        }

        protected virtual void Start()
        {
            if (Death != null)
            {
                Death.OnDie += HandleDeath;
            }
        }

        protected virtual void Update()
        {
            Core.LogicUpdate();

            StateMachine?.CurrentState.LogicUpdate();
        }

        protected virtual void FixedUpdate()
        {
            StateMachine?.CurrentState.PhysicsUpdate();
        }

        protected virtual void AnimationTrigger()
        {
            OnAnimationTrigger?.Invoke();
            StateMachine?.CurrentState.AnimationTrigger();
        }

        protected virtual void AnimationFinishTrigger()
        {
            OnAnimationFinishTrigger?.Invoke();
            StateMachine?.CurrentState.AnimationFinishTrigger();
        }

        protected virtual void HandleDeath(Entity entity)
        {
            
        }

        public virtual void Initialize()
        {
        }

        /// <summary>
        /// Rotate the entity to face a specific direction and update the Movement component's FacingDirection.
        /// </summary>
        public void RotateTowardsDirection(Vector2 targetDirection)
        {
            if (EntityData == null) return;

            float targetAngle = EntityData.GetRotationAngle(targetDirection);
            transform.rotation = Quaternion.AngleAxis(targetAngle, Vector3.forward);

            // Update Movement component's FacingDirection
            Core.GetCoreComponent<Movement>()?.SetFacingDirection(targetDirection);
        }

        protected virtual void OnDestroy()
        {
            if (Death != null)
            {
                Death.OnDie -= HandleDeath;
            }
        }

        protected virtual void OnDrawGizmosSelected()
        {
           
        }   
    }
}
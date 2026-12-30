using Powerfish.CoreSystem;
using Powerfish.CoreSystem.CoreComponents;
using Powerfish.WeaponSystem.Data;
using System;
using UnityEngine;

namespace Powerfish.WeaponSystem
{
    public class Weapon : MonoBehaviour
    {
        public event Action OnUseInput;
        public event Action OnEnter;
        public event Action OnExit;

        [field: SerializeField] public D_Weapon WeaponData { get; set; } // Set initial weapon as pistol
        public Core Core { get; private set; }

        public Stats Stats { get; private set; }


        #region Animation Event Handler
        public Animator Animator { get; private set; }
        public GameObject BaseGameObject { get; private set; }

        private bool initializeDone;
        public AnimationEventHandler AnimationEventHandler
        {
            get
            {
                if (!initializeDone)
                {
                    GetDependencies();
                }
                return eventHandler;
            }
            private set => eventHandler = value;
        }
        private AnimationEventHandler eventHandler;

        private void GetDependencies()
        {
            if (initializeDone)
                return;

            BaseGameObject = transform.Find("Base").gameObject;

            Animator = BaseGameObject.GetComponent<Animator>();
            AnimationEventHandler = BaseGameObject.GetComponent<AnimationEventHandler>();

            initializeDone = true;
        }
        #endregion

        #region Current Attack Counter
        public int CurrentAttackCounter
        {
            get => currentAttackCounter;
            private set => currentAttackCounter = value >= WeaponData.NumberOfAttacks ? 0 : value;
        }
        private int currentAttackCounter;
        #endregion

        public bool CanEnterAttack { get; private set; }
        public bool IsAttacking { get; private set; }

        private void Awake()
        {
            SetCanEnterAttack(true);
        }

        private void OnEnable()
        {
            // Subscribe to animation finish event
            if (AnimationEventHandler != null)
            {
                AnimationEventHandler.OnFinish += HandleAnimationFinish;
            }
        }

        private void OnDisable()
        {
            // Unsubscribe from events
            if (AnimationEventHandler != null)
            {
                AnimationEventHandler.OnFinish -= HandleAnimationFinish;
            }
        }

        private void HandleAnimationFinish()
        {
            if (IsAttacking)
            {
                IsAttacking = false;
                Animator.SetBool("active", false);
            }
        }

        public void Enter()
        {
            if (!CanEnterAttack || IsAttacking) return;
            OnEnter?.Invoke();

            IsAttacking = true;
            Animator.SetBool("active", true);
            Animator.SetInteger("counter", CurrentAttackCounter);
            var stats = Core.GetCoreComponent<Stats>();
            // Scale animation speed based on character's attack speed
            if (Core != null && stats != null)
            {
                float attackSpeed = stats.AttackSpeed.CurrentValue;
                Animator.speed = attackSpeed;
            }

            
        }

        public void Exit()
        {
            IsAttacking = false;
            Animator.SetBool("active", false);
            Animator.speed = 1.0f; // Reset animation speed to normal
            CurrentAttackCounter++;
            OnExit?.Invoke();
        }

        public void SetCore(Core core)
        {
            Core = core;
            Stats = Core.GetCoreComponent<Stats>();
        }

        public void SetWeaponData(D_Weapon weaponData)
        {
            if (weaponData != WeaponData && CanEnterAttack)
            {
                WeaponData = weaponData;


            }

            if (WeaponData == null)
            {
                Debug.LogWarning("WeaponData did not found on Inventory!");
                return;
            }

            ResetAttackCounter();
        }

        public void SetCanEnterAttack(bool value) => CanEnterAttack = value;

        #region private Methods
        

        private void ResetAttackCounter()
        {
            CurrentAttackCounter = 0;
        }


        // Invokes event to pass along information from the AnimationEventHandler to a non-weapon class.
        private void HandleUseInput() => OnUseInput?.Invoke();
        #endregion
    }
}

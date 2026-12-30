using Powerfish.CoreSystem;
using UnityEngine;

namespace Powerfish.WeaponSystem.WeaponComponents
{
    public abstract class WeaponComponent : MonoBehaviour
    {
        protected Weapon weapon;
        protected AnimationEventHandler AnimationEventHandler => weapon.AnimationEventHandler;

        protected bool isAttackActive;

        public virtual void Initialize() { }

        protected virtual void Awake()
        {
            weapon = GetComponent<Weapon>();
        }

        protected virtual void Start()
        {
            weapon.OnEnter += HandleEnter;
            weapon.OnExit += HandleExit;
        }

        protected virtual void Update()
        {

        }

        protected virtual void HandleEnter()
        {
            isAttackActive = true;
        }
        protected virtual void HandleExit()
        {
            isAttackActive = false;
        }

        protected virtual void OnDestroy()
        {
            weapon.OnEnter -= HandleEnter;
            weapon.OnExit -= HandleExit;
        }
    }

    public abstract class WeaponComponent<T1, T2> : WeaponComponent where T1 : ComponentDependency<T2> where T2 : ComponentData
    {
        protected T1 CurrentComponentDependency;
        protected T2 CurrentComponentData;

        protected override void HandleEnter()
        {
            base.HandleEnter();

            CurrentComponentData = CurrentComponentDependency.GetComponentData(weapon.CurrentAttackCounter);
        }

        public override void Initialize()
        {
            base.Initialize();

            CurrentComponentDependency = weapon.WeaponData.GetComponentDependency<T1>();
        }
    }
}

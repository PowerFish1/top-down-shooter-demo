using Powerfish.CombatSystem;
using Powerfish.ModifierSystem;
using UnityEngine;

namespace Powerfish.CoreSystem.CoreComponents
{
    public class KnockbackReceiver : CoreComponent, IKnockbackable
    {
        public Modifiers<Modifier<KnockbackData>, KnockbackData> Modifiers { get; } = new();

        [SerializeField] private float maxKnockbackTime = 0.2f;

        private bool isKnockbackActive;
        private float knockbackStartTime;

        private Movement movement;

        protected override void Awake()
        {
            base.Awake();

            movement = Core.GetCoreComponent<Movement>();
        }

        public override void LogicUpdate()
        {
            CheckKnockback();
        }

        public void Knockback(KnockbackData data)
        {
            data = Modifiers.ApplyAllModifiers(data);

            movement.SetVelocity(data.Strength, data.Direction);
            // movement.CanSetVelocity = false;
            isKnockbackActive = true;
            knockbackStartTime = Time.time;
        }

        private void CheckKnockback()
        {
            if (isKnockbackActive && (movement.CurrentVelocity.y <= 0.01f) || Time.time >= knockbackStartTime + maxKnockbackTime)
            {
                isKnockbackActive = false;
               // movement.CanSetVelocity = true;
            }
        }
    }
}

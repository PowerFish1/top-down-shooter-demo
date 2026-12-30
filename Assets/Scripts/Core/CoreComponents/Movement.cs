using UnityEngine;

namespace Powerfish.CoreSystem.CoreComponents
{
    public class Movement : CoreComponent
    {
        private Rigidbody2D rb;
        private RigidbodyType2D originalBodyType;

        public Vector2 CurrentVelocity { get; private set; }
        private Vector2 workspace;
        public Vector2 FacingDirection { get; private set; }
        public float CurrentRotation { get; private set; }

        public bool CanSetVelocity { get; set; }
        public bool CanSetRotation { get; set; }

        protected override void Awake()
        {
            base.Awake();

            rb = GetComponentInParent<Rigidbody2D>();
            if (rb != null)
            {
                originalBodyType = rb.bodyType;
            }

            CanSetVelocity = true;
            CanSetRotation = true;
        }


        public override void LogicUpdate()
        {
            base.LogicUpdate();

            //CurrentVelocity = rb.velocity;
            CurrentRotation = rb.rotation; // z ekseni (derece)
        }

        public void SetVelocity(Vector2 velocity)
        {
            if (rb.bodyType == RigidbodyType2D.Static)
                return;

            workspace.Set(velocity.x, velocity.y);
            SetFinalVelocity();
        }

        public void SetVelocity(float velocity, Vector2 direction)
        {
            workspace = velocity * direction;
            SetFinalVelocity();
        }

        public void SetFinalVelocity()
        {
            if (CanSetVelocity)
            {
                rb.velocity = workspace;
                CurrentVelocity = workspace;
            }
        }

        public void SetFacingDirection(Vector2 direction)
        {
            FacingDirection = direction.normalized;
        }

        public void SetFacingDirectionFromAngle(float angleInDegrees)
        {
            float angleInRadians = angleInDegrees * Mathf.Deg2Rad;
            FacingDirection = new Vector2(Mathf.Cos(angleInRadians), Mathf.Sin(angleInRadians));
        }

        public void DisableRigidbody()
        {
            if (rb != null)
            {
                originalBodyType = rb.bodyType;
                rb.bodyType = RigidbodyType2D.Kinematic;
                rb.velocity = Vector2.zero;
            }
        }

        public void EnableRigidbody()
        {
            if (rb != null)
            {
                rb.bodyType = originalBodyType;
            }
        }
    }
}
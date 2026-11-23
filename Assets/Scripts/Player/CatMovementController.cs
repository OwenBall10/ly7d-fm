using UnityEngine;

namespace Ly7d.Cat
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class CatMovementController : MonoBehaviour
    {
        [SerializeField] private CatMovementData movementData;
        [SerializeField] private CatPlayerInput playerInput;
        private Rigidbody2D body;
        private CatMovementMotor motor; // main computation for movement
        private Vector2 externalIntent;

        public CatMovementData Data => movementData;
        public Vector2 Velocity => body != null ? body.linearVelocity : Vector2.zero;
        public Vector2 Intent => motor?.Intent ?? Vector2.zero;
        public CatMovementPhase Phase => motor?.Phase ?? CatMovementPhase.Idle;
        public float PhaseProgress => motor?.PhaseProgress ?? 0f;
        public float NormalizedSpeed => movementData == null ? 0f
            : Mathf.Clamp01(Velocity.magnitude / Mathf.Max(0.01f, movementData.MaxCruiseSpeed));

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            if (movementData == null)
            {
                Debug.LogError("Missing CatMovementData.", this);
                enabled = false;
                return;
            }
            motor = new CatMovementMotor(movementData);
        }

        public void SetIntent(Vector2 intent) => externalIntent = Vector2.ClampMagnitude(intent, 1f);

        private void FixedUpdate()
        {
            Vector2 intent = playerInput != null ? playerInput.Intent : externalIntent;
            body.linearVelocity = motor.Step(intent, body.linearVelocity, Time.fixedDeltaTime);
        }

        private void OnDisable()
        {
            externalIntent = Vector2.zero;
            motor?.Reset();
            if (body != null) body.linearVelocity = Vector2.zero;
        }
    }
}

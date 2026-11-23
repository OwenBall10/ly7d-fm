using UnityEngine;

namespace Ly7d.Cat
{
    [DisallowMultipleComponent]
    public sealed class CatVisualRig : MonoBehaviour
    {
        [Header("Rig (keep the collider on the unscaled root)")]
        [SerializeField] private CatMovementController movement;
        [SerializeField] private Transform visualPivot;
        [SerializeField] private SpriteRenderer bodySprite;

        [Header("Five drawings → eight directions")]
        [SerializeField] private Sprite north;
        [SerializeField] private Sprite northEast;
        [SerializeField] private Sprite east;
        [SerializeField] private Sprite southEast;
        [SerializeField] private Sprite south;
        [Range(0f, 20f)] [SerializeField] private float facingHysteresis = 7f;

        [Header("Body personality")]
        [Tooltip("How quickly the sprite catches up to its animated pose. Higher is snappier.")]
        [Min(0.1f)] [SerializeField] private float visualResponse = 16f;
        [Tooltip("How much the cat squashes before it starts moving.")]
        [Range(0f, 0.2f)] [SerializeField] private float anticipationSquash = 0.065f;
        [Tooltip("How much the cat stretches during a running stride.")]
        [Range(0f, 0.2f)] [SerializeField] private float runningStretch = 0.045f;
        [Tooltip("How much the cat squashes as it slows to a stop.")]
        [Range(0f, 0.2f)] [SerializeField] private float stoppingSquash = 0.045f;
        [Tooltip("How far the cat bobs up and down while moving.")]
        [Min(0f)] [SerializeField] private float stepBob = 0.028f;
        [Tooltip("How much the cat leans while moving sideways.")]
        [Range(0f, 15f)] [SerializeField] private float leanDegrees = 5f;
        [Tooltip("How noticeable the gentle size change is while resting.")]
        [Range(0f, 0.05f)] [SerializeField] private float idleBreathing = 0.009f;
        [Tooltip("Seconds for one full breathing cycle.")]
        [Min(0.1f)] [SerializeField] private float breathingPeriod = 2.8f;
        [Tooltip("Distance traveled for one running stride cycle. Shorter makes the bounce quicker.")]
        [Min(0.05f)] [SerializeField] private float pawStepDistance = 0.65f;
        [Tooltip("Shape of the up-and-down bounce over one stride cycle.")]
        [SerializeField] private AnimationCurve stepBounce = new AnimationCurve(
            new Keyframe(0f, 0f, 0f, 0f), new Keyframe(0.5f, 1f, 0f, 0f),
            new Keyframe(1f, 0f, 0f, 0f));

        private Vector3 baseScale, basePosition, previousPosition;
        private Quaternion baseRotation;
        private float stride, visualSpeed, lean, breathTime;
        private int sector = 6; // South. Sectors increase counterclockwise from east.
        private bool initialized;

        private void Awake()
        {
            if (movement == null || visualPivot == null || bodySprite == null)
            {
                Debug.LogError("CatVisualRig needs its movement, visual pivot, and sprite renderer.", this);
                enabled = false;
                return;
            }
            baseScale = visualPivot.localScale;
            basePosition = visualPivot.localPosition;
            baseRotation = visualPivot.localRotation;
            initialized = true;
            ApplyFacing();
        }

        private void OnEnable() => previousPosition = transform.position;

        private void LateUpdate()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f || movement.Data == null) return;
            Vector2 displacement = transform.position - previousPosition;
            previousPosition = transform.position;
            float maxSpeed = Mathf.Max(0.01f, movement.Data.MaxCruiseSpeed);
            // Teleports must not produce a burst of footsteps or a huge visual kick.
            float distance = displacement.magnitude;
            if (distance > Mathf.Max(1f, maxSpeed * dt * 3f)) distance = 0f;
            float actualSpeed = distance / dt;
            float speed01 = Mathf.Clamp01(actualSpeed / maxSpeed);
            float blend = 1f - Mathf.Exp(-visualResponse * dt);
            visualSpeed = Mathf.Lerp(visualSpeed, speed01, blend);

            Vector2 facing = movement.Intent.sqrMagnitude > 0f ? movement.Intent : movement.Velocity;
            if (facing.sqrMagnitude > 0.0025f)
            {
                sector = ResolveFacing(facing, sector, facingHysteresis);
                ApplyFacing();
            }

            float stepDistance = Mathf.Max(0.05f, pawStepDistance);
            stride = Mathf.Repeat(stride + distance / stepDistance, 1f);
            breathTime += dt;
            float bounce = stepBounce == null ? 0f : stepBounce.Evaluate(stride);
            float breath = Mathf.Sin(breathTime * Mathf.PI * 2f / Mathf.Max(0.1f, breathingPeriod))
                * idleBreathing * (1f - visualSpeed);
            float squash = 0f;
            if (movement.Phase == CatMovementPhase.Delay) squash = anticipationSquash;
            if (movement.Phase == CatMovementPhase.Release)
                squash = stoppingSquash * Mathf.Sin(movement.PhaseProgress * Mathf.PI);
            float stretch = runningStretch * visualSpeed * bounce + breath - squash;
            Vector3 targetScale = Vector3.Scale(baseScale, new Vector3(1f - stretch, 1f + stretch, 1f));
            visualPivot.localScale = Vector3.Lerp(visualPivot.localScale, targetScale, blend);
            visualPivot.localPosition = Vector3.Lerp(visualPivot.localPosition,
                basePosition + Vector3.up * (bounce * stepBob * visualSpeed), blend);

            float targetLean = -Mathf.Clamp(movement.Velocity.x / maxSpeed, -1f, 1f) * leanDegrees;
            lean = Mathf.Lerp(lean, targetLean, blend);
            visualPivot.localRotation = baseRotation * Quaternion.Euler(0f, 0f, lean);
        }

        /// <summary>Hysteresis prevents analog-stick jitter at sector boundaries.</summary>
        public static int ResolveFacing(Vector2 direction, int previousSector, float hysteresis)
        {
            if (direction.sqrMagnitude < 0.0001f) return previousSector;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            if (Mathf.Abs(Mathf.DeltaAngle(previousSector * 45f, angle)) <= 22.5f + hysteresis)
                return previousSector;
            return (Mathf.RoundToInt(angle / 45f) + 8) % 8;
        }

        private void ApplyFacing()
        {
            Sprite sprite;
            switch (sector)
            {
                case 1: case 3: sprite = northEast; break;
                case 2: sprite = north; break;
                case 5: case 7: sprite = southEast; break;
                case 6: sprite = south; break;
                default: sprite = east; break;
            }
            if (sprite != null) bodySprite.sprite = sprite;
            bodySprite.flipX = sector >= 3 && sector <= 5;
        }

        private void OnDisable()
        {
            if (!initialized) return;
            visualPivot.localScale = baseScale;
            visualPivot.localPosition = basePosition;
            visualPivot.localRotation = baseRotation;
            stride = visualSpeed = lean = 0f;
        }
    }
}

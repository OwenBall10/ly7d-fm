using UnityEngine;

namespace Ly7d.Cat
{
    [DisallowMultipleComponent]
    public sealed class CatVisualRig : MonoBehaviour
    {
        [SerializeField] private CatMovementController movement;
        [SerializeField] private Transform visualPivot;
        [SerializeField] private SpriteRenderer bodySprite;
        [SerializeField] private Sprite north, northEast, east, southEast, south;
        [SerializeField, Range(0f, 20f)] private float facingHysteresis = 7f;
        [SerializeField, Range(0f, 0.05f)] private float breathing = 0.009f;
        [SerializeField, Min(0.1f)] private float breathingPeriod = 2.8f;
        [SerializeField, Min(0f)] private float runBob = 0.028f;
        [SerializeField, Min(0.05f)] private float pawStepDistance = 0.65f;

        private Vector3 baseScale, basePosition, previousPosition;
        private float stride, breathTime;
        private int sector = 6;
        private bool initialized;

        private void Awake()
        {
            if (movement == null || visualPivot == null || bodySprite == null)
            {
                Debug.LogError("CatVisualRig needs movement, visual pivot, and sprite renderer.", this);
                enabled = false;
                return;
            }
            baseScale = visualPivot.localScale;
            basePosition = visualPivot.localPosition;
            previousPosition = transform.position;
            initialized = true;
            ApplyFacing();
        }

        private void LateUpdate()
        {
            var dt = Time.deltaTime;
            if (dt <= 0f || movement.Data == null) return;

            var distance = Vector2.Distance(transform.position, previousPosition);
            previousPosition = transform.position;
            var speed = Mathf.Clamp01(movement.Velocity.magnitude / Mathf.Max(0.01f, movement.Data.MaxCruiseSpeed));
            var direction = movement.Intent.sqrMagnitude > 0f ? movement.Intent : movement.Velocity;
            if (direction.sqrMagnitude > 0.0025f)
            {
                sector = ResolveFacing(direction, sector, facingHysteresis);
                ApplyFacing();
            }

            stride = Mathf.Repeat(stride + distance / Mathf.Max(0.05f, pawStepDistance), 1f);
            breathTime += dt;
            var breath = Mathf.Sin(breathTime * Mathf.PI * 2f / Mathf.Max(0.1f, breathingPeriod)) * breathing * (1f - speed);
            var bob = (1f - Mathf.Cos(stride * Mathf.PI * 2f)) * 0.5f * runBob * speed;
            visualPivot.localScale = Vector3.Scale(baseScale, new Vector3(1f - breath, 1f + breath, 1f));
            visualPivot.localPosition = basePosition + Vector3.up * bob;
        }

        public static int ResolveFacing(Vector2 direction, int previous, float hysteresis)
        {
            var angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            if (Mathf.Abs(Mathf.DeltaAngle(previous * 45f, angle)) <= 22.5f + hysteresis)
                return previous;
            return (Mathf.RoundToInt(angle / 45f) + 8) % 8;
        }

        private void ApplyFacing()
        {
            bodySprite.sprite = sector switch
            {
                1 or 3 => northEast,
                2 => north,
                5 or 7 => southEast,
                6 => south,
                _ => east
            };
            bodySprite.flipX = sector is >= 3 and <= 5;
        }

        private void OnDisable()
        {
            if (!initialized) return;
            visualPivot.localScale = baseScale;
            visualPivot.localPosition = basePosition;
            stride = breathTime = 0f;
        }
    }
}

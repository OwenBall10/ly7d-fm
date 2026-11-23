using UnityEngine;

namespace Ly7d.Cat
{
    [CreateAssetMenu(menuName = "Cat/Movement Data", fileName = "CatMovementData")]
    public sealed class CatMovementData : ScriptableObject
    {
        [Header("Intent")]
        [Range(0f, 0.9f)] public float InputDeadZone = 0.12f;

        [Header("Delay → Acceleration → Sustain")]
        [Tooltip("A tiny anticipation before moving from rest. Set to zero for instant response.")]
        [Min(0f)] public float StartupDelay = 0.025f;
        [Min(0.001f)] public float AccelerationDuration = 0.22f;
        [Min(0.01f)] public float MaxCruiseSpeed = 4.2f;
        [Tooltip("Maximum change in speed per second; also limits acceleration after a collision.")]
        [Min(0.01f)] public float AccelerationRate = 38f;
        [Tooltip("Normalized time → speed fraction. A soft paw plant followed by a quick push.")]
        public AnimationCurve AccelerationCurve = new AnimationCurve(
            new Keyframe(0f, 0f, 0f, 0f),
            new Keyframe(0.18f, 0.09f, 1f, 1f),
            new Keyframe(0.55f, 0.78f, 1.5f, 1.5f),
            new Keyframe(1f, 1f, 0f, 0f));

        [Header("Turning")]
        [Tooltip("Steering response per second. Higher values grip corners more tightly.")]
        [Min(0.01f)] public float TurnResponsiveness = 16f;
        [Tooltip("Extra steering grip when reversing direction.")]
        [Min(1f)] public float ReversalGrip = 1.7f;

        [Header("Release")]
        [Min(0f)] public float ReleaseDuration = 0.16f;
        [Tooltip("Braking in units per second squared. The release curve adds a speed ceiling.")]
        [Min(0f)] public float ReleaseDrag = 18f;
        [Min(0.001f)] public float StopSpeed = 0.025f;
        [Tooltip("Normalized release time → remaining speed. Ends at zero for a clean stop.")]
        public AnimationCurve ReleaseCurve = new AnimationCurve(
            new Keyframe(0f, 1f, -1f, -1f),
            new Keyframe(0.4f, 0.35f, -1.5f, -1.5f),
            new Keyframe(1f, 0f, 0f, 0f));

        public Vector2 FilterIntent(Vector2 raw)
        {
            float magnitude = Mathf.Min(1f, raw.magnitude);
            float deadZone = Mathf.Clamp(InputDeadZone, 0f, 0.9f);
            return magnitude <= deadZone ? Vector2.zero
                : raw.normalized * Mathf.InverseLerp(deadZone, 1f, magnitude);
        }

        internal static float Sample(AnimationCurve curve, float time, float fallback)
        {
            return curve == null || curve.length == 0 ? fallback
                : Mathf.Clamp01(curve.Evaluate(Mathf.Clamp01(time)));
        }
    }
}

using UnityEngine;

namespace Ly7d.Cat
{
    [CreateAssetMenu(menuName = "Cat/Movement Data", fileName = "CatMovementData")]
    public sealed class CatMovementData : ScriptableObject
    {
        [Range(0f, 0.9f)] public float InputDeadZone = 0.12f;
        [Min(0.01f)] public float MaxCruiseSpeed = 4.2f;
        [Min(0.01f)] public float Acceleration = 24f;
        [Min(0.01f)] public float Deceleration = 30f;

        public Vector2 FilterIntent(Vector2 input)
        {
            var magnitude = Mathf.Min(1f, input.magnitude);
            var deadZone = Mathf.Clamp(InputDeadZone, 0f, 0.9f);
            return magnitude <= deadZone ? Vector2.zero
                : input.normalized * Mathf.InverseLerp(deadZone, 1f, magnitude);
        }
    }
}

using UnityEngine;

namespace Ly7d.Cat
{
    public sealed class CatMovementMotor
    {
        private readonly CatMovementData data;
        public Vector2 Intent { get; private set; }

        public CatMovementMotor(CatMovementData data) => this.data = data;

        public Vector2 Step(Vector2 input, Vector2 velocity, float deltaTime)
        {
            Intent = data.FilterIntent(input);
            var target = Intent * data.MaxCruiseSpeed;
            var rate = Intent.sqrMagnitude > 0f ? data.Acceleration : data.Deceleration;
            return Vector2.MoveTowards(velocity, target, rate * Mathf.Max(0f, deltaTime));
        }
    }
}

using UnityEngine;

namespace Ly7d.Cat
{
    public enum CatMovementPhase { Idle, Delay, Acceleration, Sustain, Release }
    public sealed class CatMovementMotor
    {
        private readonly CatMovementData data;
        private float phaseTime;
        private float attackStartSpeed;
        private float releaseStartSpeed;

        public CatMovementPhase Phase { get; private set; }
        public Vector2 Intent { get; private set; }
        public float PhaseProgress { get; private set; }

        public CatMovementMotor(CatMovementData data) { this.data = data; }

        public void Reset()
        {
            Phase = CatMovementPhase.Idle;
            Intent = Vector2.zero;
            phaseTime = PhaseProgress = attackStartSpeed = releaseStartSpeed = 0f;
        }

        public Vector2 Step(Vector2 rawIntent, Vector2 velocity, float deltaTime)
        {
            if (deltaTime <= 0f) return velocity;
            Intent = data.FilterIntent(rawIntent);
            bool moving = Intent.sqrMagnitude > 0f;
            float stopSpeed = Mathf.Max(0.001f, data.StopSpeed);

            if (!moving)
            {
                if (velocity.sqrMagnitude <= stopSpeed * stopSpeed)
                {
                    Enter(CatMovementPhase.Idle);
                    return Vector2.zero;
                }

                if (Phase != CatMovementPhase.Release)
                {
                    releaseStartSpeed = velocity.magnitude;
                    Enter(CatMovementPhase.Release);
                }

                phaseTime += deltaTime;
                PhaseProgress = Progress(data.ReleaseDuration);
                float remaining = CatMovementData.Sample(data.ReleaseCurve, PhaseProgress, 1f - PhaseProgress);
                // Never restore speed lost to a collision, even with a non-monotonic release curve.
                float speed = Mathf.Min(velocity.magnitude, releaseStartSpeed * remaining);
                speed = Mathf.Min(speed, Mathf.Max(0f, velocity.magnitude - data.ReleaseDrag * deltaTime));
                if (PhaseProgress >= 1f || speed <= stopSpeed)
                {
                    Enter(CatMovementPhase.Idle);
                    return Vector2.zero;
                }
                return velocity.normalized * speed;
            }

            if (Phase == CatMovementPhase.Idle || Phase == CatMovementPhase.Release)
            {
                attackStartSpeed = velocity.magnitude;
                Enter(attackStartSpeed <= stopSpeed && data.StartupDelay > 0f
                    ? CatMovementPhase.Delay : CatMovementPhase.Acceleration);
            }

            phaseTime += deltaTime;
            if (Phase == CatMovementPhase.Delay)
            {
                PhaseProgress = Progress(data.StartupDelay);
                if (PhaseProgress < 1f) return Vector2.zero;
                float remainder = phaseTime - data.StartupDelay;
                Enter(CatMovementPhase.Acceleration);
                phaseTime = remainder;
            }

            float targetSpeed = Mathf.Max(0.01f, data.MaxCruiseSpeed) * Intent.magnitude;
            if (Phase == CatMovementPhase.Acceleration)
            {
                PhaseProgress = Progress(data.AccelerationDuration);
                float envelope = CatMovementData.Sample(data.AccelerationCurve, PhaseProgress, PhaseProgress);
                targetSpeed = Mathf.Lerp(Mathf.Min(attackStartSpeed, targetSpeed), targetSpeed, envelope);
                if (PhaseProgress >= 1f) Enter(CatMovementPhase.Sustain);
            }

            Vector2 heading = Intent.normalized;
            // Brake lateral momentum separately so tight turns don't restart the startup envelope.
            float forward = Vector2.Dot(velocity, heading);
            Vector2 lateral = velocity - heading * forward;
            float turnRate = Mathf.Max(0.01f, data.TurnResponsiveness);
            lateral *= Mathf.Exp(-turnRate * deltaTime);
            float grip = forward < 0f ? Mathf.Max(1f, data.ReversalGrip) : 1f;
            forward = Mathf.MoveTowards(forward, targetSpeed,
                Mathf.Max(0.01f, data.AccelerationRate) * grip * deltaTime);
            return Vector2.ClampMagnitude(heading * forward + lateral, Mathf.Max(0.01f, data.MaxCruiseSpeed));
        }

        private float Progress(float duration) => duration <= 0f ? 1f : Mathf.Clamp01(phaseTime / duration);

        private void Enter(CatMovementPhase phase)
        {
            Phase = phase;
            phaseTime = 0f;
            PhaseProgress = phase == CatMovementPhase.Sustain ? 1f : 0f;
        }
    }
}

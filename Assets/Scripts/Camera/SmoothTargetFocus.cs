using UnityEngine;

namespace Ly7d.Cat
{
    [DisallowMultipleComponent]
    public sealed class SmoothTargetFocus : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private CatMovementController movement;
        [SerializeField, Min(0f)] private float leadDistance = 1.5f;
        [SerializeField, Min(0f)] private float leadSpeed = 5f;
        [SerializeField, Min(0f)] private float catchupDelay = 0.5f;
        [SerializeField, Min(0f)] private float catchupSpeed = 3f;

        private Vector2 focusOffset;
        private float idleTime;
        private Vector3 lastCameraPosition;
        private bool wasActive;

        private void Awake()
        {
            if (target == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null) target = player.transform;
            }
            if (movement == null && target != null)
                movement = target.GetComponent<CatMovementController>();
            lastCameraPosition = transform.position;
        }

        private void LateUpdate()
        {
            if (target == null || movement == null) return;

            var cameraMoved = (transform.position - lastCameraPosition).sqrMagnitude > 0.0001f;
            if (!wasActive || cameraMoved)
            {
                focusOffset = Vector2.zero;
                idleTime = 0f;
            }
            wasActive = true;

            var dt = Time.deltaTime;
            var intent = movement.Intent;
            if (intent.sqrMagnitude > 0.0001f)
            {
                idleTime = 0f;
                focusOffset = Vector2.MoveTowards(focusOffset, intent.normalized * leadDistance, leadSpeed * dt);
            }
            else
            {
                var before = Mathf.Max(0f, idleTime - catchupDelay);
                idleTime += dt;
                var after = Mathf.Max(0f, idleTime - catchupDelay);
                focusOffset = Vector2.MoveTowards(focusOffset, Vector2.zero, catchupSpeed * (after - before));
            }

            var position = target.position;
            transform.position = new Vector3(position.x + focusOffset.x, position.y + focusOffset.y, transform.position.z);
            lastCameraPosition = transform.position;
        }
    }
}

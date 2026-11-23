using UnityEngine;
using UnityEngine.InputSystem;

namespace Ly7d.Cat
{
    [DisallowMultipleComponent]
    public sealed class CatPlayerInput : MonoBehaviour
    {
        [SerializeField] private InputActionAsset inputActions;
        [SerializeField] private string moveActionPath = "Player/Move";
        private InputActionAsset runtimeActions;
        private InputAction moveAction;
        private bool hasFocus = true;

        public Vector2 Intent { get; private set; }

        private void Update()
        {
            Intent = hasFocus && moveAction != null
                ? Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>(), 1f) : Vector2.zero;
        }

        private void Awake()
        {
            if (inputActions == null)
            {
                Debug.LogError("CatPlayerInput needs an Input Actions asset.", this);
                enabled = false;
                return;
            }
            // Own our action state: disabling this cat cannot disable another listener's actions.
            runtimeActions = Instantiate(inputActions);
            moveAction = runtimeActions.FindAction(moveActionPath, false);
            if (moveAction == null)
            {
                Debug.LogError($"Missing cat movement action: {moveActionPath}", this);
                enabled = false;
            }
        }

        private void OnEnable() => moveAction?.Enable();
        private void OnDisable()
        {
            moveAction?.Disable();
            Intent = Vector2.zero;
        }
        private void OnApplicationFocus(bool focused)
        {
            hasFocus = focused;
            if (!focused) Intent = Vector2.zero;
        }
        private void OnDestroy()
        {
            if (runtimeActions != null) Destroy(runtimeActions);
        }
    }
}

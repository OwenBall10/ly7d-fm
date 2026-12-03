using Ly7d.Dialogue;
using UnityEngine;

namespace Ly7d.Cat
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CatPlayerInput), typeof(CatMovementController))]
    public sealed class CatDialogueInteractor : MonoBehaviour
    {
        [SerializeField] private DialogueController dialogueController;
        private CatPlayerInput playerInput;
        private CatMovementController movement;
        private bool subscribed;
        private bool movementCaptured;
        private bool previousMovementEnabled;

        private void Awake()
        {
            playerInput = GetComponent<CatPlayerInput>();
            movement = GetComponent<CatMovementController>();
        }

        private void Start()
        {
            // Prefabs cannot store scene references. Resolve the scene's dialogue UI once.
            if (dialogueController == null) dialogueController = FindFirstObjectByType<DialogueController>();
            Subscribe();
        }

        private void OnEnable() => Subscribe();

        private void Subscribe()
        {
            if (subscribed || dialogueController == null) return;
            dialogueController.ConversationStarted += FreezeMovement;
            dialogueController.ConversationEnded += RestoreMovement;
            subscribed = true;
            if (dialogueController.IsActive) FreezeMovement();
        }

        private void Update()
        {
            if (dialogueController == null || !dialogueController.isActiveAndEnabled) return;
            if (dialogueController.IsActive) return;
            var npc = NpcDialogue.FindNearest(transform.position);
            dialogueController.SetInteractionAvailable(npc != null);
            if (npc != null && playerInput.InteractPressedThisFrame)
                dialogueController.TryStartConversation(npc.Conversation, npc);
        }

        private void FreezeMovement()
        {
            if (movementCaptured || movement == null) return;
            previousMovementEnabled = movement.enabled;
            movementCaptured = true;
            movement.enabled = false;
        }

        private void RestoreMovement()
        {
            if (!movementCaptured) return;
            if (movement != null) movement.enabled = previousMovementEnabled;
            movementCaptured = false;
        }

        private void OnDisable()
        {
            if (dialogueController != null)
            {
                if (movementCaptured) dialogueController.EndConversation();
                dialogueController.SetInteractionAvailable(false);
                if (subscribed)
                {
                    dialogueController.ConversationStarted -= FreezeMovement;
                    dialogueController.ConversationEnded -= RestoreMovement;
                }
            }
            subscribed = false;
            RestoreMovement();
        }
    }
}

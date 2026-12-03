using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Add to component to NPCs that can be interacted with to start a conversation.
/// </summary>
namespace Ly7d.Dialogue
{
    [DisallowMultipleComponent]
    public sealed class NpcDialogue : MonoBehaviour
    {
        [SerializeField] private DialogueAsset conversation;
        [SerializeField, Min(0.1f)] private float interactionRadius = 1.5f;
        private static readonly HashSet<NpcDialogue> Available = new HashSet<NpcDialogue>();
        private DialogueController activeController;

        public DialogueAsset Conversation => conversation;
        public float InteractionRadius => interactionRadius;

        // Also reset when entering play mode with domain reload disabled.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetRegistry() => Available.Clear();

        private void OnEnable() => Available.Add(this);

        private void OnDisable()
        {
            Available.Remove(this);
            if (activeController != null && activeController.Source == this) activeController.EndConversation();
            activeController = null;
        }

        public static NpcDialogue FindNearest(Vector2 position)
        {
            NpcDialogue nearest = null;
            float nearestDistance = float.PositiveInfinity;
            foreach (var npc in Available)
            {
                if (npc == null || !npc.isActiveAndEnabled || npc.conversation == null) continue;
                float distance = ((Vector2)npc.transform.position - position).sqrMagnitude;
                if (distance > npc.interactionRadius * npc.interactionRadius) continue;
                if (distance < nearestDistance)
                {
                    nearest = npc;
                    nearestDistance = distance;
                }
            }
            return nearest;
        }

        internal void Attach(DialogueController controller) => activeController = controller;
        internal void Detach(DialogueController controller)
        {
            if (activeController == controller) activeController = null;
        }
    }
}

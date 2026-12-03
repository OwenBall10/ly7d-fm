using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Controls the flow of a conversation between the player and an NPC.
/// </summary>
namespace Ly7d.Dialogue
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(DialogueView))]
    public sealed class DialogueController : MonoBehaviour
    {
        [SerializeField] private DialogueView view;
        [SerializeField] private InputActionAsset inputActions;
        [SerializeField] private string advanceActionPath = "Dialogue/Advance";
        private InputActionAsset runtimeActions;
        private InputAction advanceAction;
        private DialogueAsset asset;
        private DialogueConversation conversation;
        private int openedFrame;
        private bool hasSource;
        private bool hasFocus = true;

        public bool IsActive => conversation != null;
        public int CurrentLineIndex { get; private set; } = -1;
        public NpcDialogue Source { get; private set; }

        // Give quests later or something
        public event Action ConversationStarted;
        public event Action ConversationEnded;

        private void Awake()
        {
            if (view == null) view = GetComponent<DialogueView>();
            if (inputActions != null)
            {
                runtimeActions = Instantiate(inputActions);
                advanceAction = runtimeActions.FindAction(advanceActionPath, false);
            }
            if (advanceAction == null)
            {
                Debug.LogError($"DialogueController needs Input Actions with '{advanceActionPath}'.", this);
                enabled = false;
            }
        }

        private void OnEnable() => advanceAction?.Enable();

        private void Update()
        {
            if (!IsActive) return;
            if (hasSource && (Source == null || !Source.isActiveAndEnabled))
            {
                EndConversation();
                return;
            }
            if (hasFocus && Time.frameCount != openedFrame && advanceAction.WasPressedThisFrame()) Advance();
        }

        public bool TryStartConversation(DialogueAsset dialogue, NpcDialogue source = null)
        {
            if (!isActiveAndEnabled || IsActive) return false;
            if (view == null || !view.IsReady)
            {
                Debug.LogError("DialogueController needs a fully assigned DialogueView.", this);
                return false;
            }
            if (!DialogueLoader.TryLoad(dialogue, out var loaded, out var error))
            {
                Debug.LogError(error, dialogue);
                return false;
            }

            asset = dialogue;
            conversation = loaded;
            Source = source;
            hasSource = source != null;
            if (Source != null) Source.Attach(this);
            CurrentLineIndex = 0;
            openedFrame = Time.frameCount;
            ShowCurrentLine();
            ConversationStarted?.Invoke();
            return true;
        }

        public void Advance()
        {
            if (!IsActive) return;
            if (view.IsTyping)
            {
                view.CompleteLine();
                return;
            }
            CurrentLineIndex++;
            if (CurrentLineIndex >= conversation.lines.Length) EndConversation();
            else ShowCurrentLine();
        }

        public void EndConversation()
        {
            if (!IsActive) return;
            if (Source != null) Source.Detach(this);
            Source = null;
            hasSource = false;
            asset = null;
            conversation = null;
            CurrentLineIndex = -1;
            if (view != null) view.Hide();
            ConversationEnded?.Invoke();
        }

        public void SetInteractionAvailable(bool available)
        {
            if (view != null) view.SetInteractionAvailable(available && !IsActive && isActiveAndEnabled);
        }

        private void ShowCurrentLine()
        {
            var line = conversation.lines[CurrentLineIndex];
            view.ShowLine(asset.FindSpeaker(line.speakerId), line.text);
        }

        private void OnApplicationFocus(bool focused) => hasFocus = focused;

        private void OnDisable()
        {
            advanceAction?.Disable();
            EndConversation();
            SetInteractionAvailable(false);
        }

        private void OnDestroy()
        {
            if (runtimeActions != null) Destroy(runtimeActions);
        }
    }
}

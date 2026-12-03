using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ly7d.Dialogue
{
    [DisallowMultipleComponent]
    public sealed class DialogueView : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private Image portrait;
        [SerializeField] private TMP_Text speakerName;
        [SerializeField] private TypewriterEffect typewriter;
        [SerializeField] private GameObject interactionHint;

        public bool IsReady => panel != null && portrait != null && speakerName != null && typewriter != null;
        public bool IsTyping => typewriter != null && typewriter.IsTyping;

        private void Awake()
        {
            Hide();
            SetInteractionAvailable(false);
        }

        public void ShowLine(SpeakerProfile speaker, string text)
        {
            panel.SetActive(true);
            SetInteractionAvailable(false);
            speakerName.text = speaker.DisplayName;
            portrait.sprite = speaker.Portrait;
            portrait.enabled = speaker.Portrait != null;
            typewriter.Play(text);
        }

        public void CompleteLine() => typewriter.Complete();

        public void Hide()
        {
            if (typewriter != null) typewriter.Clear();
            if (panel != null) panel.SetActive(false);
        }

        public void SetInteractionAvailable(bool available)
        {
            if (interactionHint != null) interactionHint.SetActive(available);
        }
    }
}

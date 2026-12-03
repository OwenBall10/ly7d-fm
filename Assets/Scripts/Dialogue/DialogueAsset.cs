using System.Collections.Generic;
using UnityEngine;

namespace Ly7d.Dialogue
{
    [CreateAssetMenu(menuName = "Dialogue/Conversation", fileName = "Conversation")]
    public sealed class DialogueAsset : ScriptableObject
    {
        [SerializeField] private TextAsset json;
        [SerializeField] private SpeakerProfile[] speakers = new SpeakerProfile[0];

        public TextAsset Json => json;
        public IReadOnlyList<SpeakerProfile> Speakers => speakers;

        public SpeakerProfile FindSpeaker(string id)
        {
            if (speakers == null) return null;
            foreach (var speaker in speakers)
                if (speaker != null && speaker.Id == id) return speaker;
            return null;
        }
    }
}

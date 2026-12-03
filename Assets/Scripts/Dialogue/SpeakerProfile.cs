using UnityEngine;

namespace Ly7d.Dialogue
{
    [CreateAssetMenu(menuName = "Dialogue/Speaker Profile", fileName = "Speaker")]
    public sealed class SpeakerProfile : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [SerializeField] private Sprite portrait;

        public string Id => id;
        public string DisplayName => displayName;
        public Sprite Portrait => portrait;
    }
}

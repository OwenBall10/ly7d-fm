using System;
using System.Collections;
using TMPro;
using UnityEngine;

namespace Ly7d.Dialogue
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(TMP_Text))]
    public sealed class TypewriterEffect : MonoBehaviour
    {
        [SerializeField] private TMP_Text textComponent;
        [SerializeField, Min(0f)] private float charactersPerSecond = 35f;
        private Coroutine reveal;
        private int characterCount;

        public bool IsTyping { get; private set; }
        public bool IsReady => textComponent != null;
        public event Action Completed;

        private void Awake()
        {
            if (textComponent == null) textComponent = GetComponent<TMP_Text>();
        }

        public void Play(string text)
        {
            StopReveal();
            if (textComponent == null) textComponent = GetComponent<TMP_Text>();
            textComponent.text = text ?? string.Empty;
            textComponent.maxVisibleCharacters = 0;
            textComponent.ForceMeshUpdate();
            characterCount = textComponent.textInfo.characterCount;
            if (characterCount == 0 || charactersPerSecond <= 0f)
            {
                Complete();
                return;
            }
            IsTyping = true;
            reveal = StartCoroutine(Reveal());
        }

        public void Complete()
        {
            StopReveal();
            if (textComponent != null) textComponent.maxVisibleCharacters = int.MaxValue;
            Completed?.Invoke();
        }

        public void Clear()
        {
            StopReveal();
            characterCount = 0;
            if (textComponent != null)
            {
                textComponent.text = string.Empty;
                textComponent.maxVisibleCharacters = 0;
            }
        }

        private IEnumerator Reveal()
        {
            float visible = 0f;
            while (visible < characterCount)
            {
                yield return null;
                visible += charactersPerSecond * Time.unscaledDeltaTime;
                textComponent.maxVisibleCharacters = Mathf.Min(characterCount, Mathf.FloorToInt(visible));
            }
            reveal = null;
            IsTyping = false;
            Completed?.Invoke();
        }

        private void StopReveal()
        {
            if (reveal != null) StopCoroutine(reveal);
            reveal = null;
            IsTyping = false;
        }

        private void OnDisable() => Clear();
    }
}

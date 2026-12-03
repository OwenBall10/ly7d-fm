using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Loads and validates dialogue JSON from a <see cref="DialogueAsset"/>.
/// If it is bad this will tell you
/// </summary>
namespace Ly7d.Dialogue
{
    [Serializable]
    public sealed class DialogueConversation
    {
        public string id;
        public DialogueLine[] lines;
    }

    [Serializable]
    public sealed class DialogueLine
    {
        public string speakerId;
        [TextArea] public string text;
    }

    public static class DialogueLoader
    {
        public static bool TryLoad(DialogueAsset asset, out DialogueConversation conversation, out string error)
        {
            conversation = null;
            error = null;
            if (asset == null || asset.Json == null)
            {
                error = "Assign a JSON TextAsset to the DialogueAsset.";
                return false;
            }

            DialogueConversation parsed;
            try
            {
                parsed = JsonUtility.FromJson<DialogueConversation>(asset.Json.text);
            }
            catch (ArgumentException exception)
            {
                error = $"Invalid dialogue JSON in '{asset.Json.name}': {exception.Message}";
                return false;
            }

            if (parsed == null || string.IsNullOrWhiteSpace(parsed.id) || parsed.lines == null || parsed.lines.Length == 0)
            {
                error = $"'{asset.Json.name}' needs a conversation id and at least one line.";
                return false;
            }

            var speakerIds = new HashSet<string>(StringComparer.Ordinal);
            if (asset.Speakers != null)
            {
                foreach (var speaker in asset.Speakers)
                {
                    if (speaker == null || string.IsNullOrWhiteSpace(speaker.Id) ||
                        string.IsNullOrWhiteSpace(speaker.DisplayName) || !speakerIds.Add(speaker.Id))
                    {
                        error = $"'{asset.name}' needs valid speaker profiles with unique ids and display names.";
                        return false;
                    }
                }
            }

            for (int i = 0; i < parsed.lines.Length; i++)
            {
                var line = parsed.lines[i];
                if (line == null || string.IsNullOrWhiteSpace(line.text))
                {
                    error = $"Conversation '{parsed.id}', line {i + 1}: text must not be empty.";
                    return false;
                }
                if (string.IsNullOrWhiteSpace(line.speakerId) || !speakerIds.Contains(line.speakerId))
                {
                    error = $"Conversation '{parsed.id}', line {i + 1}: assign a speaker profile for '{line.speakerId}'.";
                    return false;
                }
            }

            conversation = parsed;
            return true;
        }
    }
}

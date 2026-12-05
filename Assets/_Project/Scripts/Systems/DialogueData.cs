using System;
using System.Collections.Generic;
using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.Systems
{
    /// <summary>One conversation or radio message.</summary>
    [CreateAssetMenu(fileName = "Dialogue", menuName = "Project Oaza/Story/Dialogue")]
    public sealed class DialogueData : ScriptableObject
    {
        [SerializeField] private DialogueLine[] lines;
        [Tooltip("Played at the start of every line, such as a radio click for a talk over the radio.")]
        [SerializeField] private SoundData lineSound;

        public IReadOnlyList<DialogueLine> Lines => lines;
        public SoundData LineSound => lineSound;
    }

    [Serializable]
    public sealed class DialogueLine
    {
        [SerializeField] private SpeakerData speaker;
        [SerializeField, TextArea] private string text;

        public SpeakerData Speaker => speaker;
        public string Text => text;
    }
}

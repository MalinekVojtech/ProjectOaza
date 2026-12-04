using System;
using System.Collections.Generic;
using UnityEngine;

namespace ProjectOaza.Systems
{
    /// <summary>One conversation or radio message.</summary>
    [CreateAssetMenu(fileName = "Dialogue", menuName = "Project Oaza/Story/Dialogue")]
    public sealed class DialogueData : ScriptableObject
    {
        [SerializeField] private DialogueLine[] lines;

        public IReadOnlyList<DialogueLine> Lines => lines;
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

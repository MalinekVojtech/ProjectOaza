using UnityEngine;

namespace ProjectOaza.Systems
{
    /// <summary>A note, letter or log found on the island. Tells the story of the outbreak.</summary>
    [CreateAssetMenu(fileName = "Note", menuName = "Project Oaza/Story/Note")]
    public sealed class NoteData : ScriptableObject
    {
        [SerializeField] private string title = "Note";
        [Tooltip("Who wrote it and where it was found.")]
        [SerializeField] private string author;
        [SerializeField, TextArea(6, 20)] private string text;

        public string Title => title;
        public string Author => author;
        public string Text => text;
    }
}

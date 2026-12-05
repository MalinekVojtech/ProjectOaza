using UnityEngine;

namespace ProjectOaza.Systems
{
    /// <summary>Someone who talks in the story.</summary>
    [CreateAssetMenu(fileName = "Speaker", menuName = "Project Oaza/Story/Speaker")]
    public sealed class SpeakerData : ScriptableObject
    {
        [SerializeField] private string displayName;
        [SerializeField] private Color color = Color.white;
        [SerializeField] private Sprite portrait;

        [Header("Journal")]
        [Tooltip("Who this person is, for example \"Lighthouse keeper\".")]
        [SerializeField] private string role;
        [SerializeField, TextArea(3, 8)] private string bio;

        public string DisplayName => displayName;
        public string Role => role;
        public string Bio => bio;
        public Color Color => color;
        public Sprite Portrait => portrait;
    }
}

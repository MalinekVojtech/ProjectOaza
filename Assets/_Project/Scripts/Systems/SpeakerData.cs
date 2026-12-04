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

        public string DisplayName => displayName;
        public Color Color => color;
        public Sprite Portrait => portrait;
    }
}

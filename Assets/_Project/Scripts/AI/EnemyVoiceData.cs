using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.AI
{
    /// <summary>The sounds an enemy makes. Shared by enemies that should sound alike.</summary>
    [CreateAssetMenu(fileName = "Voice", menuName = "Project Oaza/Audio/Enemy Voice")]
    public sealed class EnemyVoiceData : ScriptableObject
    {
        [Tooltip("Now and then while alive.")]
        [SerializeField] private SoundData groan;
        [Tooltip("When it notices the player.")]
        [SerializeField] private SoundData alert;
        [SerializeField] private SoundData attack;
        [SerializeField] private SoundData hurt;
        [SerializeField] private SoundData death;
        [Tooltip("Seconds between two groans, picked at random from this range.")]
        [SerializeField] private Vector2 groanInterval = new Vector2(4f, 10f);

        public SoundData Groan => groan;
        public SoundData Alert => alert;
        public SoundData Attack => attack;
        public SoundData Hurt => hurt;
        public SoundData Death => death;
        public Vector2 GroanInterval => groanInterval;
    }
}

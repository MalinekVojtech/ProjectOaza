using UnityEngine;

namespace ProjectOaza.Systems
{
    /// <summary>One place the arena can be played in.</summary>
    [CreateAssetMenu(fileName = "ArenaMap", menuName = "Project Oaza/Arena Map")]
    public sealed class ArenaMapData : ScriptableObject
    {
        [SerializeField] private string displayName;
        [SerializeField] private string description;
        [Tooltip("Name of the scene. It must be in the build settings.")]
        [SerializeField] private string scene;

        public string DisplayName => displayName;
        public string Description => description;
        public string Scene => scene;
    }
}

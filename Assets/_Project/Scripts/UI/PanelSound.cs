using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.UI
{
    /// <summary>Plays a sound when this panel is shown and another when it is hidden.</summary>
    public sealed class PanelSound : MonoBehaviour
    {
        // Panels switched on and off while a scene starts should stay quiet.
        private const float QuietAfterLoad = 0.5f;

        [SerializeField] private SoundData openSound;
        [SerializeField] private SoundData closeSound;

        private void OnEnable()
        {
            if (Time.timeSinceLevelLoad > QuietAfterLoad)
            {
                GameAudio.PlayUi(openSound);
            }
        }

        private void OnDisable()
        {
            if (Time.timeSinceLevelLoad > QuietAfterLoad && gameObject.scene.isLoaded)
            {
                GameAudio.PlayUi(closeSound);
            }
        }
    }
}

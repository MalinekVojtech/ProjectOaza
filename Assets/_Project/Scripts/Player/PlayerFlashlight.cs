using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.Player
{
    /// <summary>Flashlight for dark areas.</summary>
    [RequireComponent(typeof(PlayerInputReader))]
    public sealed class PlayerFlashlight : MonoBehaviour
    {
        [SerializeField] private Light lamp;
        [SerializeField] private SoundData clickSound;

        private PlayerInputReader input;

        private void Awake()
        {
            input = GetComponent<PlayerInputReader>();
        }

        private void OnEnable()
        {
            input.FlashlightPressed += Toggle;
        }

        private void OnDisable()
        {
            input.FlashlightPressed -= Toggle;
        }

        private void Toggle()
        {
            lamp.enabled = !lamp.enabled;
            GameAudio.PlayUi(clickSound);
        }
    }
}

using System;
using UnityEngine;

namespace ProjectOaza.Core
{
    /// <summary>
    /// Lets combat ask for screen shake and hit stop without knowing who shows them.
    /// The camera listens to these events.
    /// </summary>
    public static class ImpactFeedback
    {
        /// <summary>
        /// Strength from 0 (nothing) to 1 (a big explosion right next to the camera), and where it happened.
        /// A null position means right where the player looks.
        /// </summary>
        public static event Action<float, Vector3?> ShakeRequested;

        /// <summary>How long the game should almost stop, in real seconds.</summary>
        public static event Action<float> HitStopRequested;

        public static void Shake(float strength, Vector3? position = null)
        {
            ShakeRequested?.Invoke(strength, position);
        }

        public static void HitStop(float duration)
        {
            HitStopRequested?.Invoke(duration);
        }
    }
}

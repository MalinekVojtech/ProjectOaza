using System;
using UnityEngine;

namespace ProjectOaza.Core
{
    /// <summary>Loud sounds in the world, such as gunshots and explosions. Enemies that hear one come to look.</summary>
    public static class GameNoise
    {
        /// <summary>Where the noise was made and how far it can be heard.</summary>
        public static event Action<Vector3, float> Made;

        public static void Make(Vector3 position, float radius)
        {
            if (radius > 0f)
            {
                Made?.Invoke(position, radius);
            }
        }
    }
}

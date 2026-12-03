using UnityEngine;

namespace ProjectOaza.Core
{
    /// <summary>Converts 2D screen-space input to a direction on the ground.</summary>
    public static class CameraRelativeInput
    {
        /// <summary>"Up" on the stick or keyboard always means "up" on the screen.</summary>
        public static Vector3 ToWorld(Vector2 input, Transform cameraTransform)
        {
            Quaternion yaw = Quaternion.Euler(0f, cameraTransform.eulerAngles.y, 0f);
            return yaw * new Vector3(input.x, 0f, input.y);
        }
    }
}
